using System.Net;
using System.Text;
using Hangfire;
using Hangfire.Dashboard;
using Hangfire.PostgreSql;
using Kasio.Api.Authorization;
using Kasio.Api.Errors;
using Kasio.Api.Health;
using Kasio.Api.RateLimiting;
using Kasio.Api.Security;
using Kasio.Application;
using Kasio.Application.Common.Interfaces;
using Kasio.Infrastructure.Cache;
using Kasio.Infrastructure.Cache.Store;
using Kasio.Infrastructure.Persistence;
using Kasio.Infrastructure.Persistence.Jobs;
using Kasio.Infrastructure.Persistence.ReadModel;
using Kasio.Infrastructure.Persistence.Security;
using Kasio.Infrastructure.Persistence.Seeders;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using MongoDB.Driver;
using Scalar.AspNetCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext());

    builder.Services.AddControllers();
    builder.Services.AddProblemDetails();
    builder.Services.AddExceptionHandler<DbUpdateConcurrencyExceptionHandler>();
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
    builder.Services.AddOpenApi(options =>
    {
        options.AddDocumentTransformer((document, _, _) =>
        {
            document.Info.Title = "Kasio API";

            document.Components ??= new OpenApiComponents();
            document.Components.SecuritySchemes ??= new Dictionary<string, IOpenApiSecurityScheme>(StringComparer.Ordinal);
            document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT access token: Authorization: Bearer <token>",
            };

            document.Security ??= [];
            document.Security.Add(new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Bearer", document, null)] = [],
            });

            return Task.CompletedTask;
        });
    });

    builder.Services.AddApplication();
    builder.Services.AddPersistence(builder.Configuration);
    builder.Services.AddPermissionAuthorization();
    builder.Services.AddCache(builder.Configuration);
    builder.Services.AddReadModel(builder.Configuration);
    builder.Services.AddScoped<Kasio.Api.ReadModel.ReadModelRebuilder>();

    builder.Services
        .AddOptions<LoginProtectionOptions>()
        .Bind(builder.Configuration.GetSection(LoginProtectionOptions.SectionName))
        .Validate(
            options => !string.IsNullOrWhiteSpace(options.HashSecret)
                       && Encoding.UTF8.GetByteCount(options.HashSecret) >= 32,
            "LoginProtection:HashSecret phải dài ít nhất 32 byte.")
        .ValidateOnStart();

    var writeDbConnection = builder.Configuration.GetConnectionString("WriteDb")
        ?? throw new InvalidOperationException("Thiếu ConnectionStrings:WriteDb.");
    var redisConnection = builder.Configuration.GetConnectionString("Redis")
        ?? throw new InvalidOperationException("Thiếu ConnectionStrings:Redis.");

    var hangfireEnabled = builder.Configuration.GetValue("Hangfire:Enabled", true);

    if (hangfireEnabled)
    {
        builder.Services.AddHangfire(configuration => configuration
            .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
            .UseSimpleAssemblyNameTypeSerializer()
            .UseRecommendedSerializerSettings()
            .UsePostgreSqlStorage(options => options.UseNpgsqlConnection(writeDbConnection)));

        builder.Services.AddHangfireServer();
    }

    builder.Services.AddHealthChecks()
        .AddNpgSql(writeDbConnection, name: "postgres", timeout: TimeSpan.FromSeconds(5))
        .AddMongoDb(
            provider => provider.GetRequiredService<IMongoClient>(),
            name: "mongo",
            timeout: TimeSpan.FromSeconds(5))
        .AddRedis(redisConnection, name: "redis", timeout: TimeSpan.FromSeconds(5));

    var jwtOptions = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
        ?? throw new InvalidOperationException("Thiếu cấu hình Jwt.");

    var jwtSecret = jwtOptions.Secret;
    if (string.IsNullOrWhiteSpace(jwtSecret) || Encoding.UTF8.GetByteCount(jwtSecret) < 32)
        throw new InvalidOperationException("Jwt:Secret phải dài ít nhất 32 ký tự.");

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtOptions.Issuer,
                ValidateAudience = true,
                ValidAudience = jwtOptions.Audience,
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
                ValidateLifetime = true
            };
        });

    var forwardedHeadersEnabled = builder.Configuration.GetValue("ForwardedHeaders:Enabled", false);

    if (forwardedHeadersEnabled)
    {
        builder.Services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.ForwardLimit = builder.Configuration.GetValue("ForwardedHeaders:ForwardLimit", 1);

            // Chỉ tin proxy được cấu hình; không tự động tin mọi X-Forwarded-For.
            foreach (var proxy in builder.Configuration
                         .GetSection("ForwardedHeaders:KnownProxies")
                         .Get<string[]>() ?? [])
            {
                if (IPAddress.TryParse(proxy, out var address))
                    options.KnownProxies.Add(address);
            }
        });
    }

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowCors", policy =>
        {
            var origins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
                          ?? ["http://localhost:3000"];
            policy.WithOrigins(origins)
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
    });

    var app = builder.Build();

    if (app.Configuration.GetValue("Database:MigrateOnStartup", false))
        await app.MigrateAndSeedAsync();

    if (args.Contains("--rebuild-read-model", StringComparer.Ordinal))
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<Kasio.Api.ReadModel.ReadModelRebuilder>()
            .RebuildAsync()
            .ConfigureAwait(false);
        return;
    }

    if (args.Contains("--run-invoice-maintenance", StringComparer.Ordinal))
    {
        await app.Services.GetRequiredService<DotNetCore.CAP.IBootstrapper>()
            .BootstrapAsync()
            .ConfigureAwait(false);

        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<InvoiceMaintenanceJob>()
            .RunAsync()
            .ConfigureAwait(false);

        await Task.Delay(TimeSpan.FromSeconds(3)).ConfigureAwait(false);
        return;
    }

    if (args.Contains("--run-lease-ending-soon", StringComparer.Ordinal))
    {
        await app.Services.GetRequiredService<DotNetCore.CAP.IBootstrapper>()
            .BootstrapAsync()
            .ConfigureAwait(false);

        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<LeaseEndingSoonJob>()
            .RunAsync()
            .ConfigureAwait(false);

        await Task.Delay(TimeSpan.FromSeconds(3)).ConfigureAwait(false);
        return;
    }

    if (args.Contains("--run-invoice-reminders", StringComparer.Ordinal))
    {
        await using var scope = app.Services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<InvoiceReminderJob>()
            .RunAsync()
            .ConfigureAwait(false);

        await Task.Delay(TimeSpan.FromSeconds(3)).ConfigureAwait(false);
        return;
    }

    if (forwardedHeadersEnabled)
        app.UseForwardedHeaders();

    app.UseCors("AllowCors");
    app.UseSerilogRequestLogging();
    app.UseExceptionHandler();
    app.UseStatusCodePages();
    app.UseMiddleware<LoginRateLimitMiddleware>();
    app.UseAuthentication();
    app.UseMiddleware<ApiRateLimitMiddleware>();
    app.UseAuthorization();

    // Liveness: process còn sống, không chạm hạ tầng → không bị restart vì Redis/DB chết.
    app.MapHealthChecks("/health/live", new HealthCheckOptions { Predicate = _ => false });

    // Readiness: Postgres + Mongo + Redis. Hỏng một cái → 503 để ngừng nhận traffic.
    app.MapHealthChecks("/health/ready", new HealthCheckOptions
    {
        ResponseWriter = HealthCheckResponseWriter.WriteAsync,
    });

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
        app.MapScalarApiReference(options => options.WithTitle("Kasio API"));
        app.MapGet("/", () => Results.Redirect("/scalar/index.html")).ExcludeFromDescription();
    }

    app.MapControllers();

    if (hangfireEnabled)
    {
        if (app.Environment.IsDevelopment())
        {
            app.UseHangfireDashboard("/hangfire", new DashboardOptions
            {
                Authorization = [new LocalRequestsOnlyAuthorizationFilter()],
            });
        }

        RecurringJob.AddOrUpdate<InvoiceMaintenanceJob>(
            "invoice-maintenance",
            job => job.RunAsync(CancellationToken.None),
            "*/15 * * * *");

        RecurringJob.AddOrUpdate<InvoiceReminderJob>(
            "invoice-reminders",
            job => job.RunAsync(CancellationToken.None),
            "*/15 * * * *");

        RecurringJob.AddOrUpdate<LeaseEndingSoonJob>(
            "lease-ending-soon",
            job => job.RunAsync(CancellationToken.None),
            Cron.Daily);
    }

    await app.RunAsync().ConfigureAwait(false);
}
catch (Exception ex)
{
    Log.Fatal(ex, "Host terminated unexpectedly");
    throw;
}
finally
{
    await Log.CloseAndFlushAsync().ConfigureAwait(false);
}

public partial class Program;
