using Amazon.S3;
using Amazon.S3.Model;
using Kasio.Application.Common.Interfaces;
using Microsoft.Extensions.Options;

namespace Kasio.Infrastructure.Persistence.Documents;

public sealed class S3FileStorage(
    IAmazonS3 s3,
    IOptions<StorageOptions> options) : IFileStorage
{
    public async Task<string> UploadAsync(
        string key, byte[] content, string contentType, CancellationToken cancellationToken = default)
    {
        var bucket = options.Value.Bucket
            ?? throw new InvalidOperationException("Thiếu Storage:Bucket.");

        using var stream = new MemoryStream(content);

        await s3.PutObjectAsync(new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = stream,
            ContentType = contentType,
            AutoCloseStream = false,
            CannedACL = S3CannedACL.Private
        }, cancellationToken);

        return key;
    }

    public async Task<FileDownload?> DownloadAsync(
        string key, CancellationToken cancellationToken = default)
    {
        var bucket = options.Value.Bucket
            ?? throw new InvalidOperationException("Thiếu Storage:Bucket.");

        try
        {
            using var response = await s3.GetObjectAsync(new GetObjectRequest
            {
                BucketName = bucket,
                Key = key,
            }, cancellationToken);
            using var memory = new MemoryStream();
            await response.ResponseStream.CopyToAsync(memory, cancellationToken);

            return new FileDownload(
                memory.ToArray(),
                response.Headers.ContentType ?? "application/octet-stream");
        }
        catch (AmazonS3Exception exception) when (exception.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }
}
