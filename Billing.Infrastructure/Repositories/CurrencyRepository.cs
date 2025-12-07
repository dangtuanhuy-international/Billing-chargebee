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
    }
}
