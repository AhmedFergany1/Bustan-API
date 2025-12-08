using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Categories.Commands.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/categories")]
    [Authorize(Roles = "Admin")]
    public class CategoriesController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AddCategory(
            [FromBody] AddCategoryCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(
            [FromRoute] string id, [FromBody] UpdateCategoryCommand command)
        {
            command.Id = id;
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDeleteCategory(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(new SoftDeleteCategoryCommand(id));
            return NewResult(result);
        }

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteCategory(
        //    [FromRoute] string id)
        //{
        //    var result = await Mediator.Send(new DeleteCategoryCommand(id));
        //    return NewResult(result);
        //}
    }
}
