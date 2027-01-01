using Application.Abstractions.Interfaces.Repositories;
using Domain.Entities.Base;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Infrastructure.Implementations.Repositories;

internal class ReadOnlyRepository<T>(AppDbContext appDbContext) : IReadOnlyRepository<T> where T : EntityBase
{
    private readonly DbSet<T> _set = appDbContext.Set<T>();
    private IQueryable<T> _defaultQuery => _set.AsNoTracking();

    public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken, bool ignoreQueryFilters = false)
        => await GetQuery(predicate, ignoreQueryFilters: ignoreQueryFilters).AnyAsync(cancellationToken);

    public async Task<bool> AnyAsync(CancellationToken cancellationToken, bool ignoreQueryFilters = false)
        => await GetQuery(ignoreQueryFilters: ignoreQueryFilters).AnyAsync(cancellationToken);

    public async Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
        => await GetQuery(predicate).CountAsync(cancellationToken);

    public async Task<int> CountAsync(CancellationToken cancellationToken)
        => await GetQuery().CountAsync(cancellationToken);

    public async Task<TSelector?> FirstOrDefaultAsync<TSelector>(Expression<Func<T, TSelector>> selector, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
        => await GetQuery(predicate).Select(selector).FirstOrDefaultAsync(cancellationToken);

    public async Task<TSelector?> FirstOrDefaultAsync<TSelector>(Expression<Func<T, TSelector>> selector, CancellationToken cancellationToken)
        => await GetQuery().Select(selector).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyList<TSelector>> ListAsync<TSelector>(Expression<Func<T, TSelector>> selector, Expression<Func<T, bool>> predicate, CancellationToken cancellationToken)
        => await GetQuery(predicate).Select(selector).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TSelector>> ListAsync<TSelector>(Expression<Func<T, TSelector>> selector, CancellationToken cancellationToken)
        => await GetQuery().Select(selector).ToListAsync(cancellationToken);

    private IQueryable<T> GetQuery(Expression<Func<T, bool>>? predicate = null, bool ignoreQueryFilters = false)
    {
        var query = _defaultQuery;

        if (predicate is not null)
            query = query.Where(predicate);

        if (ignoreQueryFilters)
            query = query.IgnoreQueryFilters();

        return query;
    }
}
