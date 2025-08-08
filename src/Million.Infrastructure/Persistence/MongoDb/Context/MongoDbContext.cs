using Microsoft.Extensions.Options;
using Million.Domain.Entities;
using Million.Infrastructure.Common;
using Million.Infrastructure.Persistence.MongoDb.Configurations;
using MongoDB.Driver;

namespace Million.Infrastructure.Persistence.MongoDb.Context;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly MongoDbSettings _settings;
    private static bool _isConfigured = false;
    private static readonly object _lock = new object();

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        _settings = settings.Value;
        
        var client = new MongoClient(_settings.ConnectionString);
        _database = client.GetDatabase(_settings.DatabaseName);
        
        Owners = _database.GetCollection<Owner>("owners");
        Properties = _database.GetCollection<Property>("properties");
        PropertyImages = _database.GetCollection<PropertyImage>("propertyImages");
        PropertyTraces = _database.GetCollection<PropertyTrace>("propertyTraces");
        Users = _database.GetCollection<User>("users");
        
        ConfigureCollections();
    }

    public IMongoCollection<Owner> Owners { get; }
    public IMongoCollection<Property> Properties { get; }
    public IMongoCollection<PropertyImage> PropertyImages { get; }
    public IMongoCollection<PropertyTrace> PropertyTraces { get; }
    public IMongoCollection<User> Users { get; }

    private void ConfigureCollections()
    {
        if (!_isConfigured)
        {
            lock (_lock)
            {
                if (!_isConfigured)
                {
                    OwnerConfiguration.Configure();
                    PropertyConfiguration.Configure();
                    PropertyImageConfiguration.Configure();
                    PropertyTraceConfiguration.Configure();
                    UserConfiguration.Configure();
                    
                    _isConfigured = true;
                }
            }
        }
    }

    public async Task<IClientSessionHandle> StartSessionAsync(CancellationToken cancellationToken = default)
    {
        var client = _database.Client;
        return await client.StartSessionAsync(cancellationToken: cancellationToken);
    }
}
