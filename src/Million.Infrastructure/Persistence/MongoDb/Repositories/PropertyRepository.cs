using Million.Application.Common.Interfaces;
using Million.Application.Common.Models;
using Million.Domain.Entities;
using Million.Infrastructure.Persistence.MongoDb.Context;
using MongoDB.Driver;

namespace Million.Infrastructure.Persistence.MongoDb.Repositories;

public class PropertyRepository : BaseRepository<Property>, IPropertyRepository
{
    private readonly MongoDbContext _context;

    public PropertyRepository(MongoDbContext context) 
        : base(context.Properties)
    {
        _context = context;
    }

    public async Task<Property?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<Property>> GetByOwnerIdAsync(Guid ownerId, CancellationToken cancellationToken = default)
    {
        var filter = Builders<Property>.Filter.Eq(p => p.OwnerId, ownerId);
        return await _collection.Find(filter).ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<Property>> SearchAsync(
        string? name = null, 
        string? address = null, 
        decimal? minPrice = null, 
        decimal? maxPrice = null,
        CancellationToken cancellationToken = default)
    {
        var filter = CreateSearchFilter(name, address, minPrice, maxPrice);
        return await _collection.Find(filter).ToListAsync(cancellationToken);
    }

    public async Task<(IEnumerable<Property> Properties, int TotalCount)> SearchPagedAsync(
        PaginationParameters pagination,
        string? name = null, 
        string? address = null, 
        decimal? minPrice = null, 
        decimal? maxPrice = null,
        CancellationToken cancellationToken = default)
    {
        var filter = CreateSearchFilter(name, address, minPrice, maxPrice);
        
        var totalCount = await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        
        var properties = await _collection
            .Find(filter)
            .Sort(Builders<Property>.Sort.Descending(p => p.Created))
            .Skip(pagination.Skip)
            .Limit(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return (properties, (int)totalCount);
    }

    private static FilterDefinition<Property> CreateSearchFilter(
        string? name = null, 
        string? address = null, 
        decimal? minPrice = null, 
        decimal? maxPrice = null)
    {
        var builder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>();

        if (!string.IsNullOrWhiteSpace(name))
        {
            filters.Add(builder.Regex(p => p.Name, new MongoDB.Bson.BsonRegularExpression(name, "i")));
        }

        if (!string.IsNullOrWhiteSpace(address))
        {
            filters.Add(builder.Regex(p => p.Address, new MongoDB.Bson.BsonRegularExpression(address, "i")));
        }

        if (minPrice.HasValue)
        {
            filters.Add(builder.Gte(p => p.Price, minPrice.Value));
        }

        if (maxPrice.HasValue)
        {
            filters.Add(builder.Lte(p => p.Price, maxPrice.Value));
        }

        return filters.Count > 0 ? builder.And(filters) : builder.Empty;
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.ExistsAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<bool> CodeInternalExistsAsync(
        string codeInternal, 
        Guid? excludeId = null, 
        CancellationToken cancellationToken = default)
    {
        var filterBuilder = Builders<Property>.Filter;
        var filters = new List<FilterDefinition<Property>>
        {
            filterBuilder.Eq(p => p.CodeInternal, codeInternal)
        };

        if (excludeId.HasValue)
        {
            filters.Add(filterBuilder.Ne(p => p.Id, excludeId.Value));
        }

        var finalFilter = filterBuilder.And(filters);
        var count = await _collection.CountDocumentsAsync(finalFilter, cancellationToken: cancellationToken);
        return count > 0;
    }

    public async Task<Guid> AddAsync(Property property, CancellationToken cancellationToken = default)
    {
        await AddEntityAsync(property, cancellationToken);
        return property.Id;
    }

    public async Task<bool> UpdateAsync(Property property, CancellationToken cancellationToken = default)
    {
        return await base.UpdateAsync(p => p.Id == property.Id, property, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.DeleteAsync(p => p.Id == id, cancellationToken);
    }
}
