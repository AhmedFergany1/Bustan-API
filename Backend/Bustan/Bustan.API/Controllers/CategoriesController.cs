using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Features.Categories.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/v1/categories")]
    [ApiController]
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
            [FromQuery]GetCategoryListPaginatedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] AddCategoryCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory([FromRoute] string id, [FromBody] UpdateCategoryCommand command)
        {
            command.Id = id;
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteCategoryCommand(id));
            return NewResult(result);
        }
    }
}
