using Million.Application.Common.Interfaces;
using Million.Domain.Entities;
using Million.Infrastructure.Persistence.MongoDb.Context;
using MongoDB.Driver;

namespace Million.Infrastructure.Persistence.MongoDb.Repositories;

public class OwnerRepository : BaseRepository<Owner>, IOwnerRepository
{
    public OwnerRepository(MongoDbContext context) 
        : base(context.Owners)
    {
    }

    public async Task<Owner?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.GetByIdAsync(id, cancellationToken);
    }

    public new async Task<IEnumerable<Owner>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await base.GetAllAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.ExistsAsync(o => o.Id == id, cancellationToken);
    }

    public async Task<Guid> AddAsync(Owner owner, CancellationToken cancellationToken = default)
    {
        await AddEntityAsync(owner, cancellationToken);
        return owner.Id;
    }

    public async Task<bool> UpdateAsync(Owner owner, CancellationToken cancellationToken = default)
    {
        return await base.UpdateAsync(o => o.Id == owner.Id, owner, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.DeleteAsync(o => o.Id == id, cancellationToken);
    }
}
