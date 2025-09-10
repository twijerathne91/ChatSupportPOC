using ChatSupportPOC.Domain.Interfaces;
using System.Collections.Concurrent;

namespace ChatSupportPOC.Infrastructure.Repositories;

public abstract class InMemoryRepository<T> : IRepository<T> where T : class
{
    protected readonly ConcurrentDictionary<Guid, T> _items = new();

    public virtual Task<T?> GetByIdAsync(Guid id)
    {
        _items.TryGetValue(id, out var item);
        return Task.FromResult(item);
    }

    public virtual Task<IEnumerable<T>> GetAllAsync()
    {
        return Task.FromResult<IEnumerable<T>>(_items.Values.ToList());
    }

    public virtual Task<T> AddAsync(T entity)
    {
        var id = GetEntityId(entity);
        _items[id] = entity;
        return Task.FromResult(entity);
    }

    public virtual Task<T> UpdateAsync(T entity)
    {
        var id = GetEntityId(entity);
        _items[id] = entity;
        return Task.FromResult(entity);
    }

    public virtual Task DeleteAsync(Guid id)
    {
        _items.TryRemove(id, out _);
        return Task.CompletedTask;
    }

    protected abstract Guid GetEntityId(T entity);
}
