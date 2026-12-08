namespace Kasio.Infrastructure.Persistence.Documents;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string Provider { get; init; } = "Local";
    public string LocalPath { get; init; } = "App_Data/storage";
    public string? Bucket { get; init; }
    public string? Region { get; init; }
    public string? ServiceUrl { get; init; }
    public string? AccessKey { get; init; }
    public string? SecretKey { get; init; }
    public bool ForcePathStyle { get; init; }
}
