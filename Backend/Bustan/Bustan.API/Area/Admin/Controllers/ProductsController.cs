using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Features.Products.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/products")]
    [Authorize(Roles = "Admin")]
    public class ProductsController : AppControllerBase
    {
        [HttpGet("paginated")]
        public async Task<IActionResult> GetProductsPaginated(
            [FromQuery] GetAdminProductPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductDetailsById(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(
                new GetAdminProductDetailsQuery(id));

            return NewResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(
            [FromBody] AddProductCommand request)
        {
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(
            [FromRoute] string id, [FromBody] UpdateProductCommand request)
        {
            request.Id = id;
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateProductName(
            [FromRoute] string id, [FromBody] UpdateProductNameCommand request)
        {
            request.ProductId = id;
            var result = await Mediator.Send(request);
            return NewResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDeleteProduct(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(new SoftDeleteProductCommand(id));
            return NewResult(result);
        }
        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteProduct([FromRoute] string id)
        //{
        //    var result = await Mediator.Send(new DeleteProductCommand(id));
        //    return NewResult(result);
        //}
    }
}
