using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Kasio.Application.Common.Interfaces;
using Kasio.Domain.Leases;

namespace Kasio.Application.Leases;

/// <summary>Tạo snapshot JSON + PDF + upload storage cho một LeaseVersion.</summary>
public sealed class LeaseDocument(
    ILeasePdfGenerator pdfGenerator,
    IFileStorage fileStorage)
{
    public async Task<LeaseDocumentResult> CreateAsync(
        Lease lease,
        LeaseTemplate template,
        string tenantName,
        string propertyName,
        string roomCode,
        CancellationToken cancellationToken)
    {
        var snapshot = JsonSerializer.Serialize(new
        {
            leaseId = lease.Id.Value,
            tenantId = lease.TenantId.Value,
            roomId = lease.RoomId.Value,
            roomCode,
            renterFullName = lease.RenterFullName,
            renterEmail = lease.RenterEmail,
            renterPhone = lease.RenterPhone,
            renterAddress = lease.RenterAddress,
            startDate = lease.StartDate,
            endDate = lease.EndDate,
            rent = lease.Rent,
            deposit = lease.Deposit,
            billingCycle = lease.BillingCycle,
            paymentDueDay = lease.PaymentDueDay,
            templateId = template.Id.Value,
            templateCode = template.Code,
            templateName = template.Name,
            templateVersion = template.Version,
            templateBody = template.Body,
            revisionNo = lease.CurrentRevisionNo
        });

        var contentHash = Hash(snapshot);

        var model = new LeasePdfModel(
            lease.Id.Value.ToString(),
            tenantName,
            propertyName,
            roomCode,
            lease.RenterFullName,
            lease.RenterEmail,
            lease.RenterPhone,
            lease.RenterAddress,
            lease.StartDate,
            lease.EndDate,
            lease.Rent,
            lease.Deposit,
            lease.BillingCycle,
            lease.PaymentDueDay,
            template.Name,
            template.Body,
            DateTime.UtcNow);

        var pdf = pdfGenerator.Generate(model);
        var pdfHash = Hash(pdf);
        var objectKey = $"tenant/{lease.TenantId.Value}/leases/{lease.Id.Value}/v{lease.CurrentRevisionNo}.pdf";

        var storedKey = await fileStorage.UploadAsync(
            objectKey, pdf, "application/pdf", cancellationToken);

        return new LeaseDocumentResult(snapshot, contentHash, storedKey, pdfHash);
    }

    public static string Hash(string value) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(value)));

    public static string Hash(byte[] value) =>
        Convert.ToHexString(SHA256.HashData(value));
}
