using Billing.Application.Common;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Billing.Application.Interfaces.Repositories
{
    public interface  IRepository<TEntity, TKey> where TEntity : class
    {
        Task<List<TEntity>> ListAsync(
        QueryParameters parameters,
        CancellationToken cancellationToken = default);

        Task<TEntity?> GetByIdAsync(
            TKey id,
            CancellationToken cancellationToken = default);

        Task<int> CountAsync(
            Expression<Func<TEntity, bool>>? predicate = null,
            CancellationToken cancellationToken = default);

        Task<bool> AnyAsync(
            Expression<Func<TEntity, bool>> predicate,
            CancellationToken cancellationToken = default);

        Task AddAsync(
            TEntity entity,
            CancellationToken cancellationToken = default);

        Task AddRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default);

        Task UpdateAsync(
            TEntity entity,
            CancellationToken cancellationToken = default);

        Task UpdateRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            TEntity entity,
            CancellationToken cancellationToken = default);

        Task DeleteRangeAsync(
            IEnumerable<TEntity> entities,
            CancellationToken cancellationToken = default);
    }
}
