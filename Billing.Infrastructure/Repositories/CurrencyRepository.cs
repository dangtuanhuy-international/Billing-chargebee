using System;
using System.Linq;
using Billing.Application.Common;
using Billing.Application.Interfaces.Repositories;
using Billing.Domain.Entities;
using Billing.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;


namespace Billing.Infrastructure.Repositories
{
    // COPILOT PROMPT:
    // Implement CurrencyRepository : BaseRepository<Currency, string>, ICurrencyRepository.
    // Use the base constructor to pass IDbContextFactory<BillingDbContext>.
    // Override ApplyFilter and ApplySort to support:
    //   - Search on CurrencyCode and Id when QueryParameters.Filter or Search has value.
    //   - SortBy = "currencyCode" or "id" with SortDescending flag.
    public class CurrencyRepository : BaseRepository<Currency, string>, ICurrencyRepository
    {
        public CurrencyRepository(IDbContextFactory<BillingDbContext> contextFactory) : base(contextFactory)
        {
        }

        protected override IQueryable<Currency> ApplyFilter(
            IQueryable<Currency> query,
            QueryParameters parameters)
        {
            // Use Filter value; if a Search field exists in extended parameters, it will be incorporated here by merging logic elsewhere.
            var value = parameters.Filter;

            if (!string.IsNullOrWhiteSpace(value))
            {
                var term = value.Trim();
                var termLower = term.ToLowerInvariant();

                query = query.Where(c =>
                    (!string.IsNullOrEmpty(c.Code) && c.Code.ToLowerInvariant().Contains(termLower)) ||
                    c.Id.ToString().ToLowerInvariant().Contains(termLower));
            }

            return query;
        }

        protected override IQueryable<Currency> ApplySort(
            IQueryable<Currency> query,
            QueryParameters parameters)
        {
            var sortBy = parameters.SortBy?.Trim().ToLowerInvariant();

            if (sortBy == "currencycode" || sortBy == "code")
            {
                query = parameters.SortDescending
                    ? query.OrderByDescending(c => c.Code)
                    : query.OrderBy(c => c.Code);
            }
            else if (sortBy == "id")
            {
                query = parameters.SortDescending
                    ? query.OrderByDescending(c => c.Id)
                    : query.OrderBy(c => c.Id);
            }

            return query;
        }
    }
}
