using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Features.Suppliers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SuppliersController : AppControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetSupplierByIdQuery(id));
            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetPaginated([FromQuery] GetSupplierListPaginatedQuery request)
        {
            var result = await Mediator.Send(request);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddSupplierCommand supplierCommand)
        {
            var result = await Mediator.Send(supplierCommand);
            return NewResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromRoute] string id, [FromBody] UpdateSupplierCommand supplierCommand)
        {
            supplierCommand.Id = id;
            var result = await Mediator.Send(supplierCommand);
            return NewResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteSupplierCommand(id));
            return NewResult(result);
        }
    }
}