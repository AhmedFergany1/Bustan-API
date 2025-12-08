using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Categories.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Public.Controllers
{
    [ApiController]
    [Area("Public")]
    [Route("api/v1/[area]/categories")]
    [AllowAnonymous]
    public class CategoriesController : AppControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetCategoryByIdQuery(id));
            return NewResult(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCategory()
        {
            var result = await Mediator.Send(new GetCategoryListQuery());
            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetAllPaginatedCategory(
            [FromQuery] GetCategoryListPaginatedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}
