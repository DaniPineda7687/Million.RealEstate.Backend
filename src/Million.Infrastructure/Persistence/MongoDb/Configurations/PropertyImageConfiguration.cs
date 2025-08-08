using Million.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace Million.Infrastructure.Persistence.MongoDb.Configurations;

public static class PropertyImageConfiguration
{
    private static bool _isConfigured = false;

    public static void Configure()
    {
        if (_isConfigured || BsonClassMap.IsClassMapRegistered(typeof(PropertyImage))) 
            return;

        BsonClassMap.RegisterClassMap<PropertyImage>(map =>
        {
            map.AutoMap();
            map.MapIdMember(c => c.Id)
               .SetIdGenerator(CombGuidGenerator.Instance)
               .SetSerializer(new GuidSerializer(BsonType.Binary));
               
            map.MapMember(c => c.PropertyId).SetElementName("PropertyId")
               .SetSerializer(new GuidSerializer(BsonType.Binary));
            map.MapMember(c => c.File).SetElementName("File");
            map.MapMember(c => c.Enabled).SetElementName("Enabled");
            
            map.MapConstructor(typeof(PropertyImage).GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null, Type.EmptyTypes, null)!);
        });

        _isConfigured = true;
    }
}
