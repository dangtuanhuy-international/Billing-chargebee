using System;
using System.Collections.Generic;
using System.Text;

namespace Billing.Infrastructure.Chargebee
{
    // TODO: Implement ChargebeeClient : IChargebeeClient.
// Inject HttpClient via constructor (typed client).
// BaseAddress and API key come from configuration (e.g. "Chargebee:BaseUrl", "Chargebee:ApiKey").
//
// Implement:
//   Task<IReadOnlyList<ChargebeeCurrencyDto>> GetCurrenciesAsync(CancellationToken ct = default)
// Call GET /api/v2/currencies/list
// Deserialize response according to Chargebee sample JSON:
//
// {
//   "list": [
//     { "currency": { "id": "...", "enabled": true, "currency_code": "USD", "is_base_currency": true, ... } }
//   ]
// }
//
// Flatten to a list of ChargebeeCurrencyDto.
}
