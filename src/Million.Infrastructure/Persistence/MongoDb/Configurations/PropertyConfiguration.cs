using Million.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace Million.Infrastructure.Persistence.MongoDb.Configurations;

public static class PropertyConfiguration
{
    private static bool _isConfigured = false;

    public static void Configure()
    {
        if (_isConfigured || BsonClassMap.IsClassMapRegistered(typeof(Property))) 
            return;

        BsonClassMap.RegisterClassMap<Property>(map =>
        {
            map.AutoMap();
            map.MapIdMember(c => c.Id)
               .SetIdGenerator(CombGuidGenerator.Instance)
               .SetSerializer(new GuidSerializer(BsonType.Binary));
               
            map.MapMember(c => c.OwnerId).SetElementName("OwnerId")
               .SetSerializer(new GuidSerializer(BsonType.Binary));
            map.MapMember(c => c.Name).SetElementName("Name");
            map.MapMember(c => c.Description).SetElementName("Description");
            map.MapMember(c => c.Address).SetElementName("Address");
            map.MapMember(c => c.Price).SetElementName("Price")
               .SetSerializer(new DecimalSerializer(BsonType.Decimal128));
            map.MapMember(c => c.CodeInternal).SetElementName("CodeInternal");
            map.MapMember(c => c.Year).SetElementName("Year");
            map.MapMember(c => c.Created).SetElementName("Created");
            
            map.UnmapMember(c => c.Images);
            map.UnmapMember(c => c.Traces);
            
            map.MapConstructor(typeof(Property).GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null, Type.EmptyTypes, null)!);
        });

        _isConfigured = true;
    }
}
