using System.Linq.Expressions;
using EmployeeManagement.Core.Common;
using EmployeeManagement.Core.Interfaces;

namespace EmployeeManagement.Tests.Fakes;

public sealed class InMemoryRepository<TEntity> : IRepository<TEntity>
    where TEntity : BaseEntity
{
    private readonly List<TEntity> _items;

    public InMemoryRepository(IEnumerable<TEntity>? seed = null)
    {
        _items = seed?.ToList() ?? new List<TEntity>();
    }

    public IReadOnlyList<TEntity> Items => _items;

    public Task<TEntity?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(entity => entity.Id == id));
    }

    public Task<TEntity?> GetByIdReadOnlyAsync(
        int id,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(entity => entity.Id == id));
    }

    public Task<TEntity?> GetByIdWithIncludesAsync(
        int id,
        IEnumerable<Expression<Func<TEntity, object?>>> includes,
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_items.FirstOrDefault(entity => entity.Id == id));
    }

    public Task<IReadOnlyList<TEntity>> ListAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.FromResult<IReadOnlyList<TEntity>>(_items.ToList());
    }

    public Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var compiled = predicate.Compile();
        return Task.FromResult<IReadOnlyList<TEntity>>(
            _items.Where(compiled).ToList());
    }

    public Task<PagedResult<TEntity>> GetPagedAsync(
        int pageNumber,
        int pageSize,
        Expression<Func<TEntity, bool>>? predicate = null,
        Func<IQueryable<TEntity>, IOrderedQueryable<TEntity>>? orderBy = null,
        IEnumerable<Expression<Func<TEntity, object?>>>? includes = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<TEntity> query = _items.AsQueryable();

        if (predicate is not null)
        {
            query = query.Where(predicate);
        }

        var totalCount = query.Count();

        if (orderBy is not null)
        {
            query = orderBy(query);
        }

        var items = query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult(new PagedResult<TEntity>(
            items,
            pageNumber,
            pageSize,
            totalCount));
    }

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var compiled = predicate.Compile();
        return Task.FromResult(_items.Any(compiled));
    }

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>>? predicate = null,
        CancellationToken cancellationToken = default)
    {
        if (predicate is null)
        {
            return Task.FromResult(_items.Count);
        }

        var compiled = predicate.Compile();
        return Task.FromResult(_items.Count(compiled));
    }

    public void Add(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        if (entity.Id == 0)
        {
            entity.Id = _items.Count == 0
                ? 1
                : _items.Max(item => item.Id) + 1;
        }

        _items.Add(entity);
    }

    public void Update(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        var index = _items.FindIndex(item => item.Id == entity.Id);

        if (index < 0)
        {
            _items.Add(entity);
            return;
        }

        _items[index] = entity;
    }

    public void Remove(TEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        _items.RemoveAll(item => item.Id == entity.Id);
    }
}
