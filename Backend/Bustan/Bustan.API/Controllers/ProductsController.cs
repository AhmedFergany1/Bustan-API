using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Features.Products.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/v1/products")]
    [ApiController]
    public class ProductsController : AppControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetProductByIdQuery(id));
            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetAllProductsPaginated([FromQuery] GetProductListPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] AddProductCommand request)
        {
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct([FromRoute] string id,[FromBody] UpdateProductCommand request)
        {
            request.Id = id;
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteProductCommand(id));
            return NewResult(result);
        }
    }
}
