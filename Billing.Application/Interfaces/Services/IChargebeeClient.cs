using System;
using System.Collections.Generic;
using System.Text;

namespace Billing.Application.Interfaces.Services
{
    public interface IChargebeeClient
    {
        // TODO: Define IChargebeeClient abstraction for Chargebee currencies endpoint.
        // Methods:
        // - Task<IReadOnlyList<ChargebeeCurrencyDto>> GetCurrenciesAsync(CancellationToken cancellationToken = default);
        // Use DTO that matches Chargebee "currency" JSON schema.

    }
}
