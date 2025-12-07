using Billing.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Billing.Application.Interfaces.Repositories
{
    public interface ICurrencyRepository : IRepository<Currency, string>
    {
        // Extra methods 
        // Task<Currency?> GetByCodeAsync(string currencyCode, CancellationToken ct = default);

    }
}
