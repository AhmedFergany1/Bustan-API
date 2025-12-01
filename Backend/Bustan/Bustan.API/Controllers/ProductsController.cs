using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Features.Products.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : AppControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetProductByIdQuery(id));
            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetPaginated([FromQuery] GetProductListPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddProductCommand request)
        {
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromRoute] string id,[FromBody] UpdateProductCommand request)
        {
            request.Id = id;
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteProductCommand(id));
            return NewResult(result);
        }
    }
}
