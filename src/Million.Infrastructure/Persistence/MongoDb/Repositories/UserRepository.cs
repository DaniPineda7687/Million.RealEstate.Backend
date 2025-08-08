using Million.Application.Common.Interfaces;
using Million.Domain.Entities;
using Million.Infrastructure.Persistence.MongoDb.Context;
using MongoDB.Driver;

namespace Million.Infrastructure.Persistence.MongoDb.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(MongoDbContext context) 
        : base(context.Users)
    {
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.GetByIdAsync(id, cancellationToken);
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(u => u.Email == email.ToLowerInvariant())
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _collection
            .Find(u => u.Email == email.ToLowerInvariant())
            .AnyAsync(cancellationToken);
    }

    public async Task<Guid> AddAsync(User user, CancellationToken cancellationToken = default)
    {
        await AddEntityAsync(user, cancellationToken);
        return user.Id;
    }

    public async Task<bool> UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        return await base.UpdateAsync(u => u.Id == user.Id, user, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await base.DeleteAsync(u => u.Id == id, cancellationToken);
    }
}
