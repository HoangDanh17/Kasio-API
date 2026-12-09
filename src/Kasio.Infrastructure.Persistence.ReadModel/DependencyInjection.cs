using Kasio.Application.Common.Interfaces;
using Kasio.Infrastructure.Persistence.ReadModel.Stores;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

namespace Kasio.Infrastructure.Persistence.ReadModel;

public static class DependencyInjection
{
    public static IServiceCollection AddReadModel(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration["Mongo:ConnectionString"]
            ?? throw new InvalidOperationException("Configuration 'Mongo:ConnectionString' is not set.");
        var databaseName = configuration["Mongo:Database"]
            ?? throw new InvalidOperationException("Configuration 'Mongo:Database' is not set.");

        // Driver 3.x không tự chọn GuidRepresentation; nếu để Unspecified thì mọi filter Guid đều lỗi.
        BsonSerializer.TryRegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

        services.AddSingleton<IMongoClient>(_ => new MongoClient(connectionString));
        services.AddSingleton(provider => provider.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

        services.AddSingleton<IInvoiceReadModel, InvoiceReadModel>();
        services.AddSingleton<IMeterReadingReadModel, MeterReadingReadModel>();
        services.AddSingleton<IListingReadModel, ListingReadModel>();
        services.AddSingleton<IPropertyOverviewReadModel, PropertyOverviewReadModel>();
        services.AddSingleton<IAuditLogReadModel, AuditLogReadModel>();

        return services;
    }
}
