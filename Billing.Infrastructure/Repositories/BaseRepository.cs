using Billing.Application.Common;
using Billing.Application.Interfaces.Repositories;
using Billing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq.Expressions;
using System.Text;

namespace Billing.Infrastructure.Repositories
{
    // COPILOT PROMPT:
    // Implement a generic EF Core repository using IDbContextFactory<BillingDbContext>.
    // Class: BaseRepository<TEntity, TKey> : IRepository<TEntity, TKey>
    //   where TEntity : class
    // Constructor:
    //   - Accept IDbContextFactory<BillingDbContext> and store in a protected readonly field.
    // Methods:
    //   - ListAsync(QueryParameters, CancellationToken)
    //       * Create DbContext from factory.
    //       * Start with context.Set<TEntity>().AsQueryable().
    //       * Apply optional search/filter by overriding protected virtual ApplyFilter().
    //       * Apply sorting using protected virtual ApplySort() with SortBy and SortDescending.
    //       * Apply paging with PageIndex (1-based) and PageSize.
    //   - GetByIdAsync
    //   - CountAsync
    //   - AnyAsync
    //   - AddAsync / AddRangeAsync
    //   - UpdateAsync / UpdateRangeAsync
    //   - DeleteAsync / DeleteRangeAsync
    // Also add two protected virtual helpers:
    //   - IQueryable<TEntity> ApplyFilter(IQueryable<TEntity> query, QueryParameters parameters)
    //   - IQueryable<TEntity> ApplySort(IQueryable<TEntity> query, QueryParameters parameters)
    //
    // Use "await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);" in each method.
    public class BaseRepository<TEntity, TKey> : IRepository<TEntity, TKey>
    where TEntity : class
    {

        protected readonly IDbContextFactory<BillingDbContext> _contextFactory;

        public BaseRepository(IDbContextFactory<BillingDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<List<TEntity>> ListAsync(
        QueryParameters parameters,
        CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);

            IQueryable<TEntity> query = context.Set<TEntity>();

            query = ApplyFilter(query, parameters);
            query = ApplySort(query, parameters);

            var skip = (parameters.PageIndex - 1) * parameters.PageSize;
            query = query.Skip(skip).Take(parameters.PageSize);

            return await query.ToListAsync(cancellationToken);
        }

        public async Task<TEntity?> GetByIdAsync(
            TKey id,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            return await context.Set<TEntity>().FindAsync([id], cancellationToken);
        }

        public async Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            IQueryable<TEntity> query = context.Set<TEntity>();

            if (predicate is not null)
            {
                query = query.Where(predicate);
            }

            return await query.CountAsync(cancellationToken);
        }

        public async Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            return await context.Set<TEntity>().AnyAsync(predicate, cancellationToken);
        }

        public async Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            context.Set<TEntity>().Add(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task AddRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            context.Set<TEntity>().AddRange(entities);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateAsync(
            TEntity entity,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            context.Set<TEntity>().Update(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task UpdateRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            context.Set<TEntity>().UpdateRange(entities);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(
            TEntity entity,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            context.Set<TEntity>().Remove(entity);
            await context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default)
        {
            await using var context = await _contextFactory.CreateDbContextAsync(cancellationToken);
            context.Set<TEntity>().RemoveRange(entities);
            await context.SaveChangesAsync(cancellationToken);
        }

        protected virtual IQueryable<TEntity> ApplyFilter(
            IQueryable<TEntity> query,
            QueryParameters parameters)
        {
            
            return query;
        }

        protected virtual IQueryable<TEntity> ApplySort(
            IQueryable<TEntity> query,
            QueryParameters parameters)
        {
           
            return query;
        }
    }
}
