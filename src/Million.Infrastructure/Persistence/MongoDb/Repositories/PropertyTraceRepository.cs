using Million.Application.Common.Interfaces;
using Million.Domain.Entities;
using Million.Infrastructure.Persistence.MongoDb.Context;
using MongoDB.Driver;

namespace Million.Infrastructure.Persistence.MongoDb.Repositories;

public class PropertyTraceRepository : BaseRepository<PropertyTrace>, IPropertyTraceRepository
{
    public PropertyTraceRepository(MongoDbContext context) 
        : base(context.PropertyTraces)
    {
    }

    public async Task<PropertyTrace?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<PropertyTrace>> GetByPropertyIdAsync(
        Guid propertyId, 
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(pt => pt.PropertyId == propertyId)
            .SortByDescending(pt => pt.DateSale)
            .ToListAsync(cancellationToken);
    }

    public async Task<PropertyTrace?> GetLatestByPropertyIdAsync(
        Guid propertyId, 
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(pt => pt.PropertyId == propertyId)
            .SortByDescending(pt => pt.DateSale)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid> AddAsync(PropertyTrace propertyTrace, CancellationToken cancellationToken = default)
    {
        await AddEntityAsync(propertyTrace, cancellationToken);
        return propertyTrace.Id;
    }

    public async Task<bool> UpdateAsync(PropertyTrace propertyTrace, CancellationToken cancellationToken = default)
    {
        return await base.UpdateAsync(pt => pt.Id == propertyTrace.Id, propertyTrace, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.DeleteAsync(pt => pt.Id == id, cancellationToken);
    }
}
