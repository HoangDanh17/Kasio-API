using Kasio.Application.Common.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace Kasio.Infrastructure.Persistence.Documents;

public sealed class LocalFileStorage(
    IOptions<StorageOptions> options,
    IHostEnvironment environment) : IFileStorage
{
    public async Task<string> UploadAsync(
        string key, byte[] content, string contentType, CancellationToken cancellationToken = default)
    {
        var root = Path.GetFullPath(Path.Combine(environment.ContentRootPath, options.Value.LocalPath));
        var relativeKey = key.Replace('\\', '/').TrimStart('/');
        var path = Path.GetFullPath(Path.Combine(root, relativeKey));

        if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("Storage key không hợp lệ.");

        var directory = Path.GetDirectoryName(path);

        if (directory is not null)
            Directory.CreateDirectory(directory);

        await File.WriteAllBytesAsync(path, content, cancellationToken);

        return relativeKey;
    }

    public async Task<FileDownload?> DownloadAsync(
        string key, CancellationToken cancellationToken = default)
    {
        var root = Path.GetFullPath(Path.Combine(environment.ContentRootPath, options.Value.LocalPath));
        var relativeKey = key.Replace('\\', '/').TrimStart('/');
        var path = Path.GetFullPath(Path.Combine(root, relativeKey));

        if (!path.StartsWith(root, StringComparison.OrdinalIgnoreCase) || !File.Exists(path))
            return null;

        var content = await File.ReadAllBytesAsync(path, cancellationToken);

        return new FileDownload(content, GetContentType(path));
    }

    private static string GetContentType(string path) =>
        Path.GetExtension(path).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            ".gif" => "image/gif",
            ".pdf" => "application/pdf",
            _ => "application/octet-stream",
        };
}
