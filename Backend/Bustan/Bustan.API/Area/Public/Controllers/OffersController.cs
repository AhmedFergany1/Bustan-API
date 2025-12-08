using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Offers.Enums;
using Bustan.Application.Features.Offers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Public.Controllers
{
    [ApiController]
    [Area("Public")]
    [Route("api/v1/[area]/offers")]
    [AllowAnonymous]
    public class OffersController : AppControllerBase
    {
        // Active ,ComingSoon
        [HttpGet("paginated")]
        public async Task<IActionResult> GetActiveOffers(
            [FromQuery] GetOfferListPaginatedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}

