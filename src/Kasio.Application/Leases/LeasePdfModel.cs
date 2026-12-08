namespace Kasio.Application.Leases;

public sealed record LeasePdfModel(
    string LeaseId,
    string TenantName,
    string PropertyName,
    string RoomCode,
    string RenterFullName,
    string RenterEmail,
    string RenterPhone,
    string RenterAddress,
    DateOnly StartDate,
    DateOnly EndDate,
    long Rent,
    long Deposit,
    string BillingCycle,
    int PaymentDueDay,
    string TemplateName,
    string TemplateBody,
    DateTime CreatedAt);
