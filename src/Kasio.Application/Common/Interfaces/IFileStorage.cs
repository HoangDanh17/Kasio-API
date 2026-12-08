namespace Kasio.Application.Common.Interfaces;

public interface IFileStorage
{
    Task<string> UploadAsync(
        string key, byte[] content, string contentType, CancellationToken cancellationToken = default);

    Task<FileDownload?> DownloadAsync(
        string key, CancellationToken cancellationToken = default);
}
