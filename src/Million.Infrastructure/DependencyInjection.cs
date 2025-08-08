using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Million.Application.Common.Interfaces;
using Million.Infrastructure.Common;
using Million.Infrastructure.Data.Seeders;
using Million.Infrastructure.Persistence.MongoDb.Context;
using Million.Infrastructure.Persistence.MongoDb.Repositories;
using Million.Infrastructure.Services;

namespace Million.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Configuración de MongoDB
        services.Configure<MongoDbSettings>(
            configuration.GetSection(MongoDbSettings.SectionName));

        // Configuración de JWT
        services.Configure<JwtSettings>(
            configuration.GetSection(JwtSettings.SectionName));

        // Registrar contexto de MongoDB
        services.AddScoped<MongoDbContext>();

        // Registrar repositorios directamente
        services.AddScoped<IOwnerRepository, OwnerRepository>();
        services.AddScoped<IPropertyRepository, PropertyRepository>();
        services.AddScoped<IPropertyImageRepository, PropertyImageRepository>();
        services.AddScoped<IPropertyTraceRepository, PropertyTraceRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        // Registrar servicios de infraestructura
        services.AddTransient<IDateTimeService, DateTimeService>();
        services.AddTransient<IPasswordHasher, PasswordHasher>();
        services.AddTransient<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IFileService, LocalFileService>();

        // Registrar seeder
        services.AddScoped<IDatabaseSeeder, DatabaseSeeder>();

        return services;
    }
}
