using Million.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace Million.Infrastructure.Persistence.MongoDb.Configurations;

public static class PropertyTraceConfiguration
{
    private static bool _isConfigured = false;

    public static void Configure()
    {
        if (_isConfigured || BsonClassMap.IsClassMapRegistered(typeof(PropertyTrace))) 
            return;

        BsonClassMap.RegisterClassMap<PropertyTrace>(map =>
        {
            map.AutoMap();
            map.MapIdMember(c => c.Id)
               .SetIdGenerator(CombGuidGenerator.Instance)
               .SetSerializer(new GuidSerializer(BsonType.Binary));
               
            map.MapMember(c => c.PropertyId).SetElementName("PropertyId")
               .SetSerializer(new GuidSerializer(BsonType.Binary));
            map.MapMember(c => c.DateSale).SetElementName("DateSale");
            map.MapMember(c => c.Name).SetElementName("Name");
            map.MapMember(c => c.Value).SetElementName("Value")
               .SetSerializer(new DecimalSerializer(BsonType.Decimal128));
            map.MapMember(c => c.Tax).SetElementName("Tax")
               .SetSerializer(new DecimalSerializer(BsonType.Decimal128));
            
            map.MapConstructor(typeof(PropertyTrace).GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null, Type.EmptyTypes, null)!);
        });

        _isConfigured = true;
    }
}
