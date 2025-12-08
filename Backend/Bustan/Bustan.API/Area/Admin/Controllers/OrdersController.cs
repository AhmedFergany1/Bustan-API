using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Features.Orders.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/orders")]
    [Authorize(Roles = "Admin")]
    public class OrdersController : AppControllerBase
    {

        [HttpGet("paginated")]
        public async Task<IActionResult> GetOrdersPaginated(
            [FromQuery] GetOrderListPaginatedQuery query)
        {
            var response = await Mediator.Send(query);
            return Ok(response);
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderById(
            [FromRoute] string orderId)
        {
            var response = await Mediator.Send(
                new GetOrderByIdForAdminQuery(orderId));
            return NewResult(response);
        }

        //"Content-Type": "multipart/form-data"
        [HttpPost("{orderId}/invoice")]
        public async Task<IActionResult> UploadPdfFileAsync(
            [FromRoute] string orderId,
            [FromForm] UploadInvoicePdfCommand query) 
        {
            query.OrderId = orderId;
            var response = await Mediator.Send(query);
            return Ok(response);
        }

        [HttpPut("{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatus(
            [FromRoute] string orderId,
            [FromBody] UpdateOrderStatusCommand command)
        {
            command.OrderId = orderId;

            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        [HttpDelete("{orderId}")]
        public async Task<IActionResult> SoftDeleteOrder(
            [FromRoute] string orderId)
        {
            var response = await Mediator.Send(
                new SoftDeleteOrderCommand(orderId));

            return NewResult(response);
        }
        
        //[HttpDelete("{orderId}")]
        //public async Task<IActionResult> DeleteOrder([FromRoute] string orderId)
        //{
        //    var response = await Mediator.Send(new DeleteOrderCommand(orderId));
        //    return NewResult(response);
        //}
        
    }
}
