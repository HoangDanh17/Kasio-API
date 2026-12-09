using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Kasio.Api.ReadModel;
using Kasio.Domain.Leases;
using Kasio.Domain.Users;
using Kasio.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Kasio.IntegrationTests;

public sealed class MeterInvoiceIsolationTests
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    [IntegrationFact]
    public async Task Cross_tenant_cannot_read_or_modify_other_tenant_meter_or_invoice()
    {
        using var factory = new IntegrationWebAppFactory();
        using var client = factory.CreateClient();

        var adminToken = await LoginAsync(
            client, IntegrationWebAppFactory.AdminTestEmail, IntegrationWebAppFactory.AdminTestPassword);
        Assert.True(adminToken.Length > 100, $"Admin token quá ngắn: {adminToken.Length}.");

        using (var me = await SendAsync(client, HttpMethod.Get, "/api/auth/me", adminToken))
            Assert.Equal(HttpStatusCode.OK, me.StatusCode);

        var tenantA = await CreateTenantAsync(client, adminToken, "a", "owner-a-it@kasio.local");
        var tenantB = await CreateTenantAsync(client, adminToken, "b", "owner-b-it@kasio.local");
        var ownerA = await LoginAsync(client, "owner-a-it@kasio.local", "Owner123!");
        var ownerB = await LoginAsync(client, "owner-b-it@kasio.local", "Owner123!");

        var roomA = await CreateRoomAsync(client, ownerA, tenantA.PropertyId, "A101");
        var roomB = await CreateRoomAsync(client, ownerB, tenantB.PropertyId, "B101");
        var listingB = await CreateListingAsync(client, ownerB, roomB.Id);
        await ApproveListingAsync(client, adminToken, listingB.Id);
        var leaseA = await CreateLeaseAsync(client, ownerA, roomA.Id, "a");
        var leaseB = await CreateLeaseAsync(client, ownerB, roomB.Id, "b");

        await ActivateLeaseAsync(factory, leaseA.Id, tenantA.OwnerUserId);
        await ActivateLeaseAsync(factory, leaseB.Id, tenantB.OwnerUserId);

        await CreateMeterAsync(client, ownerA, leaseA.Id);
        var meterB = await CreateMeterAsync(client, ownerB, leaseB.Id);
        await SubmitMeterAsync(client, ownerB, meterB.Id);
        await ConfirmMeterAsync(client, ownerB, meterB.Id);
        var invoiceB = await CreateInvoiceAsync(client, ownerB, leaseB.Id, meterB.Id);

        await RebuildReadModelAsync(factory);

        await AssertCrossTenantBlockedAsync(client, ownerA, leaseB.Id, meterB.Id, invoiceB.Id);
        await AssertListsIsolatedAsync(client, ownerA, ownerB, roomA.Id, roomB.Id);
        await AssertListingIsolatedAsync(client, ownerA, ownerB, listingB.Id);
        await AssertPropertyOverviewAsync(client, adminToken, tenantA.PropertyId, "a");
        await AssertConditionReportIsolatedAsync(client, ownerA, ownerB, leaseB.Id);
    }

    private static async Task AssertConditionReportIsolatedAsync(
        HttpClient client, string ownerA, string ownerB, Guid leaseBId)
    {
        var report = await CreateConditionReportAsync(client, ownerB, leaseBId);
        Assert.Equal("Draft", report.Status);

        using var submit = await SendAsync(
            client, HttpMethod.Post, $"/api/condition-reports/{report.Id}/submit", ownerB);
        Assert.Equal(HttpStatusCode.OK, submit.StatusCode);

        var bReports = await GetAsync<List<ConditionReportDto>>(
            client, $"/api/condition-reports?leaseId={leaseBId}", ownerB);
        Assert.Single(bReports);

        var aReports = await GetAsync<List<ConditionReportDto>>(
            client, $"/api/condition-reports?leaseId={leaseBId}", ownerA);
        Assert.Empty(aReports);

        using var crossTenant = await SendAsync(
            client, HttpMethod.Get, $"/api/condition-reports/{report.Id}", ownerA);
        Assert.Equal(HttpStatusCode.NotFound, crossTenant.StatusCode);

        using var pdf = await SendAsync(
            client, HttpMethod.Get, $"/api/condition-reports/{report.Id}/pdf", ownerB);
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("application/pdf", pdf.Content.Headers.ContentType?.MediaType);
    }

    private static async Task<ConditionReportDto> CreateConditionReportAsync(
        HttpClient client, string ownerToken, Guid leaseId)
    {
        using var response = await SendAsync(
            client,
            HttpMethod.Post,
            "/api/condition-reports",
            ownerToken,
            new { leaseId, type = "CheckIn", note = "Integration check-in", items = (object?)null });
        response.EnsureSuccessStatusCode();
        return await ReadAsync<ConditionReportDto>(response);
    }

    private static async Task AssertPropertyOverviewAsync(
        HttpClient client, string adminToken, Guid propertyId, string suffix)
    {
        var property = await GetAsync<PlatformPropertyOverviewDto>(
            client, $"/api/platform/properties/{propertyId}", adminToken);

        Assert.Equal($"Integration Property {suffix}", property.Name);
        Assert.Equal($"Integration Tenant {suffix}", property.TenantName);
        Assert.NotNull(property.Owner);
        Assert.Equal($"Owner {suffix}", property.Owner.FullName);
    }

    private static async Task AssertListingIsolatedAsync(
        HttpClient client, string ownerA, string ownerB, Guid listingBId)
    {
        var aListings = await GetAsync<PagedDto>(
            client, "/api/listings?page=1&pageSize=10", ownerA);
        Assert.Equal(0, aListings.TotalCount);

        var bListings = await GetAsync<PagedDto>(
            client, "/api/listings?page=1&pageSize=10", ownerB);
        Assert.Equal(1, bListings.TotalCount);

        var publicListings = await GetAsync<PagedDto>(
            client, "/api/marketplace/listings?page=1&pageSize=10&minArea=10&maxArea=30&amenities=Wifi", ownerA);
        Assert.Equal(1, publicListings.TotalCount);

        using var update = await SendAsync(
            client, HttpMethod.Put, $"/api/listings/{listingBId}", ownerA, UpdateListingBody());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);

        using var close = await SendAsync(
            client, HttpMethod.Post, $"/api/listings/{listingBId}/close", ownerA);
        Assert.Equal(HttpStatusCode.NotFound, close.StatusCode);
    }

    private static async Task AssertCrossTenantBlockedAsync(
        HttpClient client, string ownerA, Guid leaseBId, Guid meterBId, Guid invoiceBId)
    {
        using var update = await SendAsync(
            client, HttpMethod.Put, $"/api/meter-readings/{meterBId}", ownerA, UpdateMeterBody());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);

        using var submit = await SendAsync(
            client, HttpMethod.Post, $"/api/meter-readings/{meterBId}/submit", ownerA);
        Assert.Equal(HttpStatusCode.NotFound, submit.StatusCode);

        using var createInvoice = await SendAsync(
            client, HttpMethod.Post, "/api/invoices", ownerA, InvoiceBody(leaseBId, meterBId));
        Assert.Equal(HttpStatusCode.NotFound, createInvoice.StatusCode);

        using var voidInvoice = await SendAsync(
            client, HttpMethod.Post, $"/api/invoices/{invoiceBId}/void", ownerA);
        Assert.Equal(HttpStatusCode.NotFound, voidInvoice.StatusCode);
    }

    private static async Task AssertListsIsolatedAsync(
        HttpClient client, string ownerA, string ownerB, Guid roomAId, Guid roomBId)
    {
        var aOwnMeters = await GetAsync<PagedDto>(
            client, $"/api/meter-readings?roomId={roomAId}", ownerA);
        Assert.Equal(1, aOwnMeters.TotalCount);

        var bOnAMeters = await GetAsync<PagedDto>(
            client, $"/api/meter-readings?roomId={roomAId}", ownerB);
        Assert.Equal(0, bOnAMeters.TotalCount);

        var bOwnMeters = await GetAsync<PagedDto>(
            client, $"/api/meter-readings?roomId={roomBId}", ownerB);
        Assert.Equal(1, bOwnMeters.TotalCount);

        var aOnBMeters = await GetAsync<PagedDto>(
            client, $"/api/meter-readings?roomId={roomBId}", ownerA);
        Assert.Equal(0, aOnBMeters.TotalCount);

        var bOwnInvoices = await GetAsync<PagedDto>(
            client, $"/api/invoices?roomId={roomBId}", ownerB);
        Assert.Equal(1, bOwnInvoices.TotalCount);

        var aOnBInvoices = await GetAsync<PagedDto>(
            client, $"/api/invoices?roomId={roomBId}", ownerA);
        Assert.Equal(0, aOnBInvoices.TotalCount);
    }

    private static async Task ActivateLeaseAsync(
        IntegrationWebAppFactory factory, Guid leaseId, Guid ownerUserId)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<KasioDbContext>();
        var lease = await db.Leases.FirstAsync(item => item.Id == new LeaseId(leaseId));

        lease.SetInvitation($"integration-{leaseId:N}", DateTime.UtcNow.AddHours(1));
        var activated = lease.Activate(new UserId(ownerUserId));
        Assert.False(activated.IsError);

        await db.SaveChangesAsync();
    }

    private static async Task RebuildReadModelAsync(IntegrationWebAppFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<ReadModelRebuilder>().RebuildAsync();
    }

    private static async Task<string> LoginAsync(HttpClient client, string email, string password)
    {
        using var response = await SendAsync(
            client, HttpMethod.Post, "/api/auth/login", body: new { email, password });
        response.EnsureSuccessStatusCode();
        return (await ReadAsync<TokenDto>(response)).AccessToken;
    }

    private static async Task<TenantDto> CreateTenantAsync(
        HttpClient client, string adminToken, string suffix, string ownerEmail)
    {
        var body = new
        {
            tenantName = $"Integration Tenant {suffix}",
            property = new
            {
                name = $"Integration Property {suffix}",
                address = "12 Integration Street",
                province = "Ho Chi Minh",
                ward = "Ben Thanh",
            },
            owner = new
            {
                fullName = $"Owner {suffix}",
                email = ownerEmail,
                password = "Owner123!",
                phoneNumber = "0901234567",
                address = "12 Integration Street",
                gender = 0,
                dob = new DateTime(1995, 5, 5, 0, 0, 0, DateTimeKind.Utc),
            },
        };

        using var response = await SendAsync(
            client, HttpMethod.Post, "/api/platform/tenants", adminToken, body);
        response.EnsureSuccessStatusCode();
        return await ReadAsync<TenantDto>(response);
    }

    private static async Task<RoomDto> CreateRoomAsync(
        HttpClient client, string ownerToken, Guid propertyId, string code)
    {
        var body = new
        {
            code,
            area = 20m,
            rent = 1_000_000L,
            deposit = 1_000_000L,
        };

        using var response = await SendAsync(
            client, HttpMethod.Post, $"/api/properties/{propertyId}/rooms", ownerToken, body);
        response.EnsureSuccessStatusCode();
        return await ReadAsync<RoomDto>(response);
    }

    private static async Task<LeaseDto> CreateLeaseAsync(
        HttpClient client, string ownerToken, Guid roomId, string suffix)
    {
        var templateId = await GetTemplateIdAsync(client, ownerToken);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var body = new
        {
            roomId,
            renterFullName = $"Renter {suffix}",
            renterEmail = $"renter-{suffix}-it@kasio.local",
            renterPhone = "0901234567",
            renterAddress = "12 Integration Street",
            renterGender = 0,
            renterDob = new DateTime(1995, 5, 5, 0, 0, 0, DateTimeKind.Utc),
            templateId,
            startDate = today.AddDays(1),
            endDate = today.AddYears(1),
            rent = 1_000_000L,
            deposit = 1_000_000L,
            billingCycle = "Monthly",
            paymentDueDay = 5,
        };

        using var response = await SendAsync(client, HttpMethod.Post, "/api/leases", ownerToken, body);
        response.EnsureSuccessStatusCode();
        return await ReadAsync<LeaseDto>(response);
    }

    private static async Task<ListingDto> CreateListingAsync(
        HttpClient client, string ownerToken, Guid roomId)
    {
        var body = new
        {
            roomId,
            title = "Integration listing for cross tenant test",
            description = "Integration listing description for cross tenant isolation test.",
            rent = 1_000_000L,
            deposit = 1_000_000L,
            area = 20m,
            addressHidden = false,
            amenities = new[] { "Wifi" },
            photos = new[] { new { url = "https://example.com/it.jpg", isCover = true } },
        };

        using var response = await SendAsync(
            client, HttpMethod.Post, "/api/listings", ownerToken, body);
        response.EnsureSuccessStatusCode();
        return await ReadAsync<ListingDto>(response);
    }

    private static async Task ApproveListingAsync(
        HttpClient client, string adminToken, Guid listingId)
    {
        using var response = await SendAsync(
            client, HttpMethod.Post, $"/api/platform/listings/{listingId}/approve", adminToken);
        response.EnsureSuccessStatusCode();
    }

    private static object UpdateListingBody() => new
    {
        title = "Edited integration listing title",
        description = "Edited integration listing description for isolation test.",
        rent = 1_100_000L,
        deposit = 1_000_000L,
        area = 21m,
        addressHidden = true,
        amenities = new[] { "Wifi" },
        photos = new[] { new { url = "https://example.com/it.jpg", isCover = true } },
    };

    private static async Task<Guid> GetTemplateIdAsync(HttpClient client, string ownerToken)
    {
        using var response = await SendAsync(
            client, HttpMethod.Get, "/api/lease-templates/available", ownerToken);
        response.EnsureSuccessStatusCode();
        var templates = await ReadAsync<List<LeaseTemplateDto>>(response);

        return templates.Count > 0
            ? templates[0].Id
            : throw new InvalidOperationException("Không có lease template khả dụng.");
    }

    private static async Task<MeterReadingDto> CreateMeterAsync(
        HttpClient client, string ownerToken, Guid leaseId)
    {
        var body = new
        {
            leaseId,
            periodYear = 2028,
            periodMonth = 1,
            electricityPreviousReading = 100m,
            electricityCurrentReading = 150m,
            waterPreviousReading = 50m,
            waterCurrentReading = 55m,
            electricityUnitPrice = 3_500L,
            waterUnitPrice = 12_000L,
            note = "integration test",
        };

        using var response = await SendAsync(
            client, HttpMethod.Post, "/api/meter-readings", ownerToken, body);
        response.EnsureSuccessStatusCode();
        return await ReadAsync<MeterReadingDto>(response);
    }

    private static async Task SubmitMeterAsync(
        HttpClient client, string ownerToken, Guid meterReadingId)
    {
        using var response = await SendAsync(
            client, HttpMethod.Post, $"/api/meter-readings/{meterReadingId}/submit", ownerToken);
        response.EnsureSuccessStatusCode();
    }

    private static async Task ConfirmMeterAsync(
        HttpClient client, string ownerToken, Guid meterReadingId)
    {
        using var response = await SendAsync(
            client, HttpMethod.Post, $"/api/meter-readings/{meterReadingId}/confirm", ownerToken);
        response.EnsureSuccessStatusCode();
    }

    private static async Task<InvoiceDto> CreateInvoiceAsync(
        HttpClient client, string ownerToken, Guid leaseId, Guid meterReadingId)
    {
        using var response = await SendAsync(
            client, HttpMethod.Post, "/api/invoices", ownerToken, InvoiceBody(leaseId, meterReadingId));
        response.EnsureSuccessStatusCode();
        return await ReadAsync<InvoiceDto>(response);
    }

    private static object InvoiceBody(Guid leaseId, Guid meterReadingId) => new
    {
        leaseId,
        meterReadingId,
        roomRent = 1_000_000L,
        serviceFee = 0L,
        otherFee = 0L,
        dueDate = new DateOnly(2028, 2, 5),
    };

    private static object UpdateMeterBody() => new
    {
        periodYear = 2028,
        periodMonth = 1,
        electricityPreviousReading = 100m,
        electricityCurrentReading = 160m,
        waterPreviousReading = 50m,
        waterCurrentReading = 56m,
        electricityUnitPrice = 3_500L,
        waterUnitPrice = 12_000L,
        meterReplaced = false,
    };

    private static async Task<T> GetAsync<T>(HttpClient client, string path, string token)
    {
        using var response = await SendAsync(client, HttpMethod.Get, path, token);
        response.EnsureSuccessStatusCode();
        return await ReadAsync<T>(response);
    }

    private static async Task<HttpResponseMessage> SendAsync(
        HttpClient client, HttpMethod method, string path, string? token = null, object? body = null)
    {
        using var request = new HttpRequestMessage(method, path);

        if (token is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        if (body is not null)
            request.Content = JsonContent.Create(body, options: JsonOptions);

        return await client.SendAsync(request);
    }

    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        return await response.Content.ReadFromJsonAsync<T>(JsonOptions)
            ?? throw new InvalidOperationException($"Không đọc được {typeof(T).Name}.");
    }

    private sealed record TokenDto(string AccessToken);
    private sealed record TenantDto(Guid TenantId, Guid PropertyId, Guid OwnerUserId);
    private sealed record RoomDto(Guid Id);
    private sealed record LeaseTemplateDto(Guid Id);
    private sealed record LeaseDto(Guid Id);
    private sealed record MeterReadingDto(Guid Id);
    private sealed record InvoiceDto(Guid Id);
    private sealed record ListingDto(Guid Id);
    private sealed record PlatformPropertyOverviewDto(
        string Name, string TenantName, PlatformPersonDto? Owner);
    private sealed record ConditionReportDto(Guid Id, string Status, string Type);
    private sealed record PlatformPersonDto(Guid UserId, string FullName);
    private sealed record PagedDto(int TotalCount);
}
