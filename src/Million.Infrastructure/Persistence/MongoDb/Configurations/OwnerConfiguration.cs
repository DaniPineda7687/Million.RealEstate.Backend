using Million.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Conventions;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace Million.Infrastructure.Persistence.MongoDb.Configurations;

public static class OwnerConfiguration
{
    private static bool _isConfigured = false;

    public static void Configure()
    {
        if (_isConfigured || BsonClassMap.IsClassMapRegistered(typeof(Owner))) 
            return;

        BsonClassMap.RegisterClassMap<Owner>(map =>
        {
            map.AutoMap();
            map.MapIdMember(c => c.Id)
               .SetIdGenerator(CombGuidGenerator.Instance)
               .SetSerializer(new GuidSerializer(BsonType.Binary));
               
            map.MapMember(c => c.Name).SetElementName("Name");
            map.MapMember(c => c.Address).SetElementName("Address");
            map.MapMember(c => c.Photo).SetElementName("Photo");
            map.MapMember(c => c.Birthday).SetElementName("Birthday");
            
            map.MapConstructor(typeof(Owner).GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null, Type.EmptyTypes, null)!);
        });

        _isConfigured = true;
    }
}
