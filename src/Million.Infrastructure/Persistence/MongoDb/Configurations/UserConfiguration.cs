using Million.Domain.Entities;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.IdGenerators;
using MongoDB.Bson.Serialization.Serializers;

namespace Million.Infrastructure.Persistence.MongoDb.Configurations;

public static class UserConfiguration
{
    private static bool _isConfigured = false;

    public static void Configure()
    {
        if (_isConfigured || BsonClassMap.IsClassMapRegistered(typeof(User))) 
            return;

        BsonClassMap.RegisterClassMap<User>(map =>
        {
            map.AutoMap();
            map.MapIdMember(c => c.Id)
               .SetIdGenerator(CombGuidGenerator.Instance)
               .SetSerializer(new GuidSerializer(BsonType.Binary));
               
            map.MapMember(c => c.Email).SetElementName("Email");
            map.MapMember(c => c.PasswordHash).SetElementName("PasswordHash");
            map.MapMember(c => c.Role).SetElementName("Role");
            map.MapMember(c => c.FirstName).SetElementName("FirstName");
            map.MapMember(c => c.LastName).SetElementName("LastName");
            map.MapMember(c => c.OwnerId).SetElementName("OwnerId")
               .SetSerializer(new NullableSerializer<Guid>(new GuidSerializer(BsonType.Binary)));
            map.MapMember(c => c.CreatedAt).SetElementName("CreatedAt");
            map.MapMember(c => c.IsActive).SetElementName("IsActive");
            
            map.MapConstructor(typeof(User).GetConstructor(
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance,
                null, Type.EmptyTypes, null)!);
        });

        _isConfigured = true;
    }
}
