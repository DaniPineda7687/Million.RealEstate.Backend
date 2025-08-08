using MongoDB.Driver;
using System.Linq.Expressions;

namespace Million.Infrastructure.Persistence.MongoDb.Repositories;

public abstract class BaseRepository<T> where T : class
{
    protected readonly IMongoCollection<T> _collection;

    protected BaseRepository(IMongoCollection<T> collection)
    {
        _collection = collection;
    }

    public virtual async Task<T?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
    {
        var filter = Builders<T>.Filter.Eq("_id", id);
        return await _collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _collection.Find(_ => true).ToListAsync(cancellationToken);
    }

    public virtual async Task<IEnumerable<T>> FindAsync(
        Expression<Func<T, bool>> filter, 
        CancellationToken cancellationToken = default)
    {
        return await _collection.Find(filter).ToListAsync(cancellationToken);
    }

    public virtual async Task<T?> FindOneAsync(
        Expression<Func<T, bool>> filter, 
        CancellationToken cancellationToken = default)
    {
        return await _collection.Find(filter).FirstOrDefaultAsync(cancellationToken);
    }

    protected virtual async Task AddEntityAsync(T entity, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(entity, cancellationToken: cancellationToken);
    }

    public virtual async Task AddManyAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
    {
        await _collection.InsertManyAsync(entities, cancellationToken: cancellationToken);
    }

    public virtual async Task<bool> UpdateAsync(
        Expression<Func<T, bool>> filter, 
        T entity, 
        CancellationToken cancellationToken = default)
    {
        var result = await _collection.ReplaceOneAsync(filter, entity, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public virtual async Task<bool> DeleteAsync(
        Expression<Func<T, bool>> filter, 
        CancellationToken cancellationToken = default)
    {
        var result = await _collection.DeleteOneAsync(filter, cancellationToken);
        return result.DeletedCount > 0;
    }

    public virtual async Task<bool> ExistsAsync(
        Expression<Func<T, bool>> filter, 
        CancellationToken cancellationToken = default)
    {
        var count = await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
        return count > 0;
    }

    public virtual async Task<long> CountAsync(
        Expression<Func<T, bool>>? filter = null, 
        CancellationToken cancellationToken = default)
    {
        filter ??= _ => true;
        return await _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);
    }
}
