using System.Text;
using Amazon;
using Amazon.Runtime;
using Amazon.S3;
using Kasio.Application.Common.Interfaces;
using Kasio.Application.Leases;
using Kasio.Domain.Repositories;
using Kasio.Infrastructure.Persistence.Auditing;
using Kasio.Infrastructure.Persistence.Common;
using Kasio.Infrastructure.Persistence.Documents;
using Kasio.Infrastructure.Persistence.Jobs;
using Kasio.Infrastructure.Persistence.Messaging;
using Kasio.Infrastructure.Persistence.ReadModelSync;
using Kasio.Infrastructure.Persistence.Repositories;
using Kasio.Infrastructure.Persistence.Security;
using Kasio.Infrastructure.Persistence.Seeders;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Kasio.Infrastructure.Persistence;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        var postgres = configuration.GetConnectionString("WriteDb")
            ?? throw new InvalidOperationException("Thiếu ConnectionStrings:WriteDb.");

        services.AddDbContext<KasioDbContext>(options => options.UseNpgsql(postgres));
        AddMessaging(services, configuration);
        AddDocuments(services, configuration);

        services.AddScoped<PermissionSeeder>();
        services.AddScoped<RoleSeeder>();
        services.AddScoped<LeaseTemplateSeeder>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ITenantRepository, TenantRepository>();
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IRoomRepository, RoomRepository>();
        services.AddScoped<ILeaseRepository, LeaseRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<INotificationRepository, NotificationRepository>();
        services.AddScoped<IConditionReportRepository, ConditionReportRepository>();
        services.AddScoped<IMeterReadingRepository, MeterReadingRepository>();
        services.AddScoped<IListingRepository, ListingRepository>();
        services.AddScoped<IViewingRequestRepository, ViewingRequestRepository>();
        services.AddScoped<ITicketRepository, TicketRepository>();
        services.AddScoped<ILeaseTemplateRepository, LeaseTemplateRepository>();
        services.AddScoped<ILeaseVersionRepository, LeaseVersionRepository>();
        services.AddScoped<ILeaseRevisionRepository, LeaseRevisionRepository>();
        services.AddScoped<ILeaseSignatureRepository, LeaseSignatureRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();

        services.AddScoped<IUserPermissionReader, UserPermissionReader>();
        services.AddScoped<IPlatformTenantReader, PlatformTenantReader>();
        services.AddScoped<IReportReader, ReportReader>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IEventPublisher, CapEventPublisher>();
        services.AddScoped<InvoiceMaintenanceJob>();
        services.AddScoped<InvoiceReminderJob>();
        services.AddScoped<LeaseEndingSoonJob>();
        services.AddScoped<PropertyOverviewProjector>();
        services.AddScoped<AuditLogProjector>();

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.SectionName))
            .Validate(o => !string.IsNullOrWhiteSpace(o.Secret) && Encoding.UTF8.GetByteCount(o.Secret) >= 32,
              "Jwt:Secret phải dài ít nhất 32 ký tự.")
            .Validate(o => o.RefreshTokenMaxSessionDays > 0,
              "Jwt:RefreshTokenMaxSessionDays phải lớn hơn 0.")
            .ValidateOnStart();

        services.AddSingleton<IPasswordHasher, PasswordHasher>();
        services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }

    private static void AddMessaging(IServiceCollection services, IConfiguration configuration)
    {
        var rabbit = configuration.GetSection("RabbitMQ");
        var rabbitHost = rabbit["HostName"] ?? throw new InvalidOperationException("Thiếu RabbitMQ:HostName.");
        var rabbitUser = rabbit["UserName"] ?? throw new InvalidOperationException("Thiếu RabbitMQ:UserName.");
        var rabbitPass = rabbit["Password"] ?? throw new InvalidOperationException("Thiếu RabbitMQ:Password.");
        var rabbitPort = rabbit.GetValue("Port", 5672);
        var exchange = rabbit["ExchangeName"] ?? "medicare.events";

        services.AddCap(x =>
        {
            x.UseEntityFramework<KasioDbContext>();   // outbox dùng chung KasioDbContext
            x.UseRabbitMQ(o =>
            {
                o.HostName = rabbitHost;
                o.Port = rabbitPort;
                o.UserName = rabbitUser;
                o.Password = rabbitPass;
                o.ExchangeName = exchange;
            });

            x.DefaultGroupName = "Kasio.api";
            x.FailedRetryCount = 5;
            x.FailedRetryInterval = 60;                 // giây
            x.SucceedMessageExpiredAfter = 24 * 3600;   // dọn message thành công sau 1 ngày

            if (configuration.GetValue<bool>("Cap:EnableDashboard"))
                x.UseDashboard();
        })
        .AddSubscriberAssembly(typeof(AuditLogConsumer));

        services.AddScoped<AuditLogConsumer>();
    }

    private static void AddDocuments(IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<StorageOptions>().Bind(configuration.GetSection(StorageOptions.SectionName));
        services.AddOptions<SmtpOptions>().Bind(configuration.GetSection(SmtpOptions.SectionName));
        services.AddOptions<LeaseOptions>().Bind(configuration.GetSection(LeaseOptions.SectionName));

        services.AddSingleton<ILeasePdfGenerator, LeasePdfGenerator>();
        services.AddSingleton<IConditionReportPdfGenerator, ConditionReportPdfGenerator>();
        services.AddSingleton<IEmailSender, SmtpEmailSender>();
        services.AddScoped<LeaseDocument>();

        var storage = configuration.GetSection(StorageOptions.SectionName).Get<StorageOptions>()
            ?? new StorageOptions();

        if (string.Equals(storage.Provider, "S3", StringComparison.OrdinalIgnoreCase))
        {
            services.AddSingleton<IAmazonS3>(_ => CreateS3Client(storage));
            services.AddSingleton<IFileStorage, S3FileStorage>();
        }
        else
        {
            services.AddSingleton<IFileStorage, LocalFileStorage>();
        }
    }

    private static AmazonS3Client CreateS3Client(StorageOptions storage)
    {
        var config = new AmazonS3Config
        {
            ForcePathStyle = storage.ForcePathStyle
        };

        if (!string.IsNullOrWhiteSpace(storage.Region))
            config.RegionEndpoint = RegionEndpoint.GetBySystemName(storage.Region);

        if (!string.IsNullOrWhiteSpace(storage.ServiceUrl))
            config.ServiceURL = storage.ServiceUrl;

        return !string.IsNullOrWhiteSpace(storage.AccessKey)
            && !string.IsNullOrWhiteSpace(storage.SecretKey)
            ? new AmazonS3Client(new BasicAWSCredentials(storage.AccessKey, storage.SecretKey), config)
            : new AmazonS3Client(config);
    }
}
