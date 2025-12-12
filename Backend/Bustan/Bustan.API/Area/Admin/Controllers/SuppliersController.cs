using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Features.Suppliers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/suppliers")]
    [Authorize(Roles = "Admin")]
    public class SuppliersController : AppControllerBase
    {
        [HttpGet("paginated")]
        public async Task<IActionResult> GetSuppliersPaginated(
            [FromQuery] GetSupplierListPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSupplierById(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(new GetSupplierByIdQuery(id));
            return NewResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplier(
            [FromBody] AddSupplierCommand supplierCommand)
        {
            var result = await Mediator.Send(supplierCommand);
            return NewResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(
            [FromRoute] string id, [FromBody]UpdateSupplierCommand supplierCommand)
        {
            supplierCommand.Id = id;
            var result = await Mediator.Send(supplierCommand);
            return NewResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDeleteSupplier(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(
                new SoftDeleteSupplierCommand(id));
            return NewResult(result);
        }

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteSupplier([FromRoute] string id)
        //{
        //    var result = await Mediator.Send(new DeleteSupplierCommand(id));
        //    return NewResult(result);
        //}
    }
}
