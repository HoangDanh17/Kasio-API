namespace Kasio.Application.Leases;

public sealed record LeaseDocumentResult(
    string Snapshot, string ContentHash, string PdfObjectKey, string PdfHash);
