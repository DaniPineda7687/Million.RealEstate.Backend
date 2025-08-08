using Million.Application.Common.Interfaces;
using Million.Domain.Entities;
using Million.Infrastructure.Persistence.MongoDb.Context;
using MongoDB.Driver;

namespace Million.Infrastructure.Persistence.MongoDb.Repositories;

public class PropertyImageRepository : BaseRepository<PropertyImage>, IPropertyImageRepository
{
    public PropertyImageRepository(MongoDbContext context) 
        : base(context.PropertyImages)
    {
    }

    public async Task<PropertyImage?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<PropertyImage>> GetByPropertyIdAsync(
        Guid propertyId, 
        CancellationToken cancellationToken = default)
    {
        return await base.FindAsync(pi => pi.PropertyId == propertyId, cancellationToken);
    }

    public async Task<PropertyImage?> GetFirstEnabledByPropertyIdAsync(
        Guid propertyId, 
        CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(pi => pi.PropertyId == propertyId && pi.Enabled)
            .SortBy(pi => pi.File)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid> AddAsync(PropertyImage propertyImage, CancellationToken cancellationToken = default)
    {
        await AddEntityAsync(propertyImage, cancellationToken);
        return propertyImage.Id;
    }

    public async Task<bool> UpdateAsync(PropertyImage propertyImage, CancellationToken cancellationToken = default)
    {
        return await base.UpdateAsync(pi => pi.Id == propertyImage.Id, propertyImage, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.DeleteAsync(pi => pi.Id == id, cancellationToken);
    }
}
