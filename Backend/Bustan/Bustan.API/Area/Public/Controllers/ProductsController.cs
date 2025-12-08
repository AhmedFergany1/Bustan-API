using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Products.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Public.Controllers
{
    [ApiController]
    [Area("Public")]
    [Route("api/v1/[area]/products")]
    [AllowAnonymous]
    public class ProductsController : AppControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPublicProductDetailsById(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(
                new GetPublicProductDetailsQuery(id));

            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetPublicProductsPaginated(
            [FromQuery] GetPublicProductPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }
    }
}
