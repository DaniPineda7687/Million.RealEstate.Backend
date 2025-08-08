using Million.Application.Common.Interfaces;
using Million.Domain.Entities;
using Million.Infrastructure.Persistence.MongoDb.Context;
using Million.Infrastructure.Services;
using MongoDB.Driver;

namespace Million.Infrastructure.Data.Seeders;

public interface IDatabaseSeeder
{
    Task SeedAsync(CancellationToken cancellationToken = default);
}

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly MongoDbContext _context;
    private readonly IDateTimeService _dateTimeService;
    private readonly IPasswordHasher _passwordHasher;

    public DatabaseSeeder(
        MongoDbContext context, 
        IDateTimeService dateTimeService,
        IPasswordHasher passwordHasher)
    {
        _context = context;
        _dateTimeService = dateTimeService;
        _passwordHasher = passwordHasher;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await CreateIndexesAsync(cancellationToken);

            var ownerCount = await _context.Owners.CountDocumentsAsync(FilterDefinition<Owner>.Empty, cancellationToken: cancellationToken);
            var userCount = await _context.Users.CountDocumentsAsync(FilterDefinition<User>.Empty, cancellationToken: cancellationToken);
            var propertyCount = await _context.Properties.CountDocumentsAsync(FilterDefinition<Property>.Empty, cancellationToken: cancellationToken);
            
            if (ownerCount > 0 && userCount > 0 && propertyCount > 0)
            {
                return;
            }

            if (ownerCount == 0)
            {
                await SeedOwnersAsync(cancellationToken);
            }
            
            if (userCount == 0)
            {
                await SeedUsersAsync(cancellationToken);
            }
            
            if (propertyCount == 0)
            {
                await SeedPropertiesAsync(cancellationToken);
            }
        }
        catch (Exception ex)
        {
            throw;
        }
    }

    private async Task CreateIndexesAsync(CancellationToken cancellationToken)
    {
        var ownerIndexKeys = Builders<Owner>.IndexKeys.Ascending(o => o.Name);
        await _context.Owners.Indexes.CreateOneAsync(
            new CreateIndexModel<Owner>(ownerIndexKeys), 
            cancellationToken: cancellationToken);

        var propertyIndexKeys = Builders<Property>.IndexKeys
            .Ascending(p => p.Name)
            .Ascending(p => p.Address)
            .Ascending(p => p.Price)
            .Ascending(p => p.Year);
        await _context.Properties.Indexes.CreateOneAsync(
            new CreateIndexModel<Property>(propertyIndexKeys), 
            cancellationToken: cancellationToken);

        var imageIndexKeys = Builders<PropertyImage>.IndexKeys.Ascending(pi => pi.PropertyId);
        await _context.PropertyImages.Indexes.CreateOneAsync(
            new CreateIndexModel<PropertyImage>(imageIndexKeys), 
            cancellationToken: cancellationToken);

        var traceIndexKeys = Builders<PropertyTrace>.IndexKeys
            .Ascending(pt => pt.PropertyId)
            .Descending(pt => pt.DateSale);
        await _context.PropertyTraces.Indexes.CreateOneAsync(
            new CreateIndexModel<PropertyTrace>(traceIndexKeys), 
            cancellationToken: cancellationToken);
    }

    private async Task SeedOwnersAsync(CancellationToken cancellationToken)
    {
        if (!await _context.Owners.Find(_ => true).AnyAsync(cancellationToken))
        {
            var owners = new List<Owner>
            {
                Owner.Create(
                    "Test Owner",
                    "123 Main Street, Test City, TC 12345",
                    "https://images.unsplash.com/photo-1507003211169-0a1dd7228f2d?w=150&h=150&fit=crop&crop=face",
                    DateTime.Parse("1980-01-15")
                ),
                Owner.Create(
                    "John Smith",
                    "456 Oak Avenue, Real City, RC 54321",
                    "https://images.unsplash.com/photo-1472099645785-5658abf4ff4e?w=150&h=150&fit=crop&crop=face",
                    DateTime.Parse("1975-06-20")
                ),
                Owner.Create(
                    "Sarah Johnson",
                    "789 Pine Street, Property Town, PT 98765",
                    "https://images.unsplash.com/photo-1494790108755-2616b612b765?w=150&h=150&fit=crop&crop=face",
                    DateTime.Parse("1985-03-10")
                )
            };

            await _context.Owners.InsertManyAsync(owners, cancellationToken: cancellationToken);
        }
    }

    private async Task SeedUsersAsync(CancellationToken cancellationToken)
    {
        if (!await _context.Users.Find(_ => true).AnyAsync(cancellationToken))
        {
            var owners = await _context.Owners.Find(_ => true).ToListAsync(cancellationToken);
            var testOwner = owners.FirstOrDefault();
            
            if (testOwner != null)
            {
                var hashedPassword = _passwordHasher.HashPassword("TestPassword123!");
                
                var users = new List<User>
                {
                    User.CreateOwner(
                        "owner@test.com",
                        hashedPassword,
                        "Test",
                        "Owner",
                        testOwner.Id
                    )
                };

                await _context.Users.InsertManyAsync(users, cancellationToken: cancellationToken);
            }
        }
    }

    private async Task SeedPropertiesAsync(CancellationToken cancellationToken)
    {
        var owners = await _context.Owners.Find(FilterDefinition<Owner>.Empty).ToListAsync(cancellationToken);
        
        var properties = new List<Property>
        {
            Property.Create(
                "Casa Moderna en Zona Norte",
                "Hermosa casa de 3 pisos con acabados de lujo, ubicada en el exclusivo sector norte de la ciudad. Cuenta con jardín privado y garaje para 2 vehículos.",
                "Calle 127 #15-23, Zona Norte, Bogotá",
                850000000m,
                280m,
                2018,
                owners[0].Id
            ),
            Property.Create(
                "Apartamento Vista Panorámica",
                "Moderno apartamento en piso 18 con vista panorámica a toda la ciudad. Acabados premium y ubicación privilegiada en el centro financiero.",
                "Carrera 11 #93-45, Chapinero, Bogotá",
                650000000m,
                120m,
                2020,
                owners[1].Id
            ),
            Property.Create(
                "Casa Campestre con Piscina",
                "Espectacular casa campestre con piscina, zona BBQ y amplios jardines. Perfecta para descanso familiar en las afueras de la ciudad.",
                "Vereda Los Pinos, Km 5 Vía La Calera",
                1200000000m,
                450m,
                2015,
                owners[2].Id
            ),
            Property.Create(
                "Penthouse de Lujo",
                "Exclusivo penthouse de dos niveles con terraza privada, jacuzzi y vista 360°. Lo máximo en elegancia y comodidad urbana.",
                "Avenida 19 #103-85, Zona Rosa, Bogotá",
                2100000000m,
                350m,
                2021,
                owners[0].Id
            ),
            Property.Create(
                "Casa Tradicional Centro Histórico",
                "Encantadora casa colonial restaurada en el corazón del centro histórico. Conserva su arquitectura original con comodidades modernas.",
                "Calle 12 #3-45, La Candelaria, Bogotá",
                450000000m,
                180m,
                1952,
                owners[1].Id
            ),
            Property.Create(
                "Apartamento Familiar",
                "Cómodo apartamento de 3 habitaciones en conjunto residencial con zonas comunes completas: piscina, gimnasio y salón social.",
                "Carrera 68D #25B-78, Kennedy, Bogotá",
                320000000m,
                95m,
                2019,
                owners[0].Id
            )
        };

        await _context.Properties.InsertManyAsync(properties, cancellationToken: cancellationToken);

        await SeedPropertyImagesAsync(properties, cancellationToken);
        await SeedPropertyTracesAsync(properties, cancellationToken);
    }

    private async Task SeedPropertyImagesAsync(List<Property> properties, CancellationToken cancellationToken)
    {
        var propertyImages = new List<PropertyImage>();

        propertyImages.AddRange(new[]
        {
            PropertyImage.Create(properties[0].Id, "https://images.unsplash.com/photo-1564013799919-ab600027ffc6?w=800", true),
            PropertyImage.Create(properties[0].Id, "https://images.unsplash.com/photo-1565182999561-18d7dc61c393?w=800", true),
            PropertyImage.Create(properties[0].Id, "https://images.unsplash.com/photo-1512917774080-9991f1c4c750?w=800", true)
        });

        propertyImages.AddRange(new[]
        {
            PropertyImage.Create(properties[1].Id, "https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?w=800", true),
            PropertyImage.Create(properties[1].Id, "https://images.unsplash.com/photo-1493809842364-78817add7ffb?w=800", true)
        });

        propertyImages.AddRange(new[]
        {
            PropertyImage.Create(properties[2].Id, "https://images.unsplash.com/photo-1449824913935-59a10b8d2000?w=800", true),
            PropertyImage.Create(properties[2].Id, "https://images.unsplash.com/photo-1571055107559-3e67626fa8be?w=800", true),
            PropertyImage.Create(properties[2].Id, "https://images.unsplash.com/photo-1544984243-ec57ea16fe25?w=800", true)
        });

        propertyImages.AddRange(new[]
        {
            PropertyImage.Create(properties[3].Id, "https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?w=800", true),
            PropertyImage.Create(properties[3].Id, "https://images.unsplash.com/photo-1484154218962-a197022b5858?w=800", true)
        });

        propertyImages.AddRange(new[]
        {
            PropertyImage.Create(properties[4].Id, "https://images.unsplash.com/photo-1518780664697-55e3ad937233?w=800", true),
            PropertyImage.Create(properties[4].Id, "https://images.unsplash.com/photo-1505691723518-36a5ac3be353?w=800", true)
        });

        propertyImages.AddRange(new[]
        {
            PropertyImage.Create(properties[5].Id, "https://images.unsplash.com/photo-1560448204-e02f11c3d0e2?w=800", true),
            PropertyImage.Create(properties[5].Id, "https://images.unsplash.com/photo-1586023492125-27b2c045efd7?w=800", true)
        });

        await _context.PropertyImages.InsertManyAsync(propertyImages, cancellationToken: cancellationToken);
    }

    private async Task SeedPropertyTracesAsync(List<Property> properties, CancellationToken cancellationToken)
    {
        var propertyTraces = new List<PropertyTrace>();

        propertyTraces.AddRange(new[]
        {
            PropertyTrace.Create(
                _dateTimeService.UtcNow.AddYears(-5),
                "Compra inicial del desarrollador",
                650000000m,
                750000000m,
                properties[0].Id
            ),
            PropertyTrace.Create(
                _dateTimeService.UtcNow.AddYears(-2),
                "Venta a propietario actual después de remodelación",
                750000000m,
                850000000m,
                properties[0].Id
            ),

            PropertyTrace.Create(
                _dateTimeService.UtcNow.AddYears(-3),
                "Venta de constructora a primer propietario",
                580000000m,
                650000000m,
                properties[1].Id
            ),

            PropertyTrace.Create(
                _dateTimeService.UtcNow.AddYears(-8),
                "Compra inicial como terreno",
                300000000m,
                800000000m,
                properties[2].Id
            ),
            PropertyTrace.Create(
                _dateTimeService.UtcNow.AddYears(-6),
                "Venta después de construcción",
                800000000m,
                1000000000m,
                properties[2].Id
            ),
            PropertyTrace.Create(
                _dateTimeService.UtcNow.AddYears(-1),
                "Venta con mejoras en jardines y piscina",
                1000000000m,
                1200000000m,
                properties[2].Id
            ),

            PropertyTrace.Create(
                _dateTimeService.UtcNow.AddMonths(-6),
                "Venta de penthouse terminado",
                1900000000m,
                2100000000m,
                properties[3].Id
            )
        });

        await _context.PropertyTraces.InsertManyAsync(propertyTraces, cancellationToken: cancellationToken);
    }
}
