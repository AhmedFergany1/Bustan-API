using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Features.Orders.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class OrdersController : AppControllerBase
    {
        [Authorize]
        [HttpPost("orders")]
        public async Task<IActionResult> AddOrderAsync(AddOrderCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        [Authorize]
        [HttpPut("orders/{orderId}/status")]
        public async Task<IActionResult> UpdateOrderStatusAsync(
            [FromRoute] string orderId,
            [FromBody] UpdateOrderStatusCommand command)
        {
            command.OrderId = orderId;

            var response = await Mediator.Send(command);
            return NewResult(response);
        }

        [Authorize]
        [HttpGet("orders/my-orders/{orderId}")]
        public async Task<IActionResult> GetOrderByIdAsync(
            [FromRoute]string orderId)
        {
            var response = await Mediator.Send(new GetMyOrderByIdQuery(orderId));
            return NewResult(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/orders/{orderId}")]
        public async Task<IActionResult> GetOrderByIdForAdminAsync(
            [FromRoute]string orderId)
        {
            var response = await Mediator.Send(new GetOrderByIdForAdminQuery(orderId));
            return NewResult(response);
        }

        [Authorize]
        [HttpGet("orders/my-order/paginated")]
        public async Task<IActionResult> GetMyOrderPaginatedAsync(
            [FromQuery] GetOrderListPaginatedQuery query)
        {
            var response = await Mediator.Send(query);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/orders/paginated")]
        public async Task<IActionResult> GetAllOrdersPaginatedAsync(
            [FromQuery] GetOrderListPaginatedQuery query)
        {
            var response = await Mediator.Send(query);
            return Ok(response);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin/orders/{orderId}/upload-pdf")]
        public async Task<IActionResult> UploadPdfFileAsync(
            [FromRoute] string orderId,
            [FromBody] UploadInvoicePdfCommand query)
        {
            query.OrderId = orderId;
            var response = await Mediator.Send(query);
            return Ok(response);
        }
    }
}
