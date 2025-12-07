using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Billing.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CurrenciesController : ControllerBase
    {
        // TODO: Create CurrenciesController : ControllerBase with [ApiController] and [Route("api/[controller]")].
        // Inject ICurrencyService via constructor.
        // Endpoints:
        // - [HttpGet] GetPaged([FromQuery] QueryParameters parameters) => ApiResult<PagedResult<CurrencyDto>>.
        // - [HttpGet("{id}")] GetById(string id).
        // - [HttpPost] Create(CreateCurrencyDto dto).
        // - [HttpPut("{id}")] Update(string id, UpdateCurrencyDto dto).
        // - [HttpDelete("{id}")] Delete(string id).
        // - [HttpPost("sync")] SyncFromChargebee() that calls ICurrencyService.SyncFromChargebeeAsync.
        // Protect write endpoints with [Authorize] and allow read with [AllowAnonymous] or [Authorize] as needed.

    }
}
