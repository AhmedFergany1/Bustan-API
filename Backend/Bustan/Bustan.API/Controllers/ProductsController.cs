using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Features.Products.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/v1")]
    [ApiController]
    public class ProductsController : AppControllerBase
    {
        [HttpGet("admin/products/{id}")]
        public async Task<IActionResult> GetAdminProductDetailsById(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(
                new GetAdminProductDetailsQuery(id));

            return NewResult(result);
        }

        [HttpGet("products/{id}")]
        public async Task<IActionResult> GetPublicProductDetailsById(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(
                new GetPublicProductDetailsQuery(id));

            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("admin/products")]
        public async Task<IActionResult> AddProduct(
            [FromBody] AddProductCommand request)
        {
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("admin/products/{id}")]
        public async Task<IActionResult> UpdateProduct(
            [FromRoute] string id,[FromBody] UpdateProductCommand request)
        {
            request.Id = id;
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("admin/products/{id}")]
        public async Task<IActionResult> DeleteProduct([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteProductCommand(id));
            return NewResult(result);
        }

        [HttpGet("admin/products/paginated")]
        public async Task<IActionResult> GetAdminProductsPaginated(
            [FromQuery] GetAdminProductPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("products/paginated")]
        public async Task<IActionResult> GetPublicProductsPaginated(
            [FromQuery] GetPublicProductPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }
    }
}
