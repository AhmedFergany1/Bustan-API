using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Features.Orders.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.User.Controllers
{
    [ApiController]
    [Area("User")]
    [Route("api/v1/[area]/orders")]
    [Authorize]
    public class OrdersController : AppControllerBase
    {
        [HttpGet("paginated")]
        public async Task<IActionResult> GetMyOrderPaginatedAsync(
            [FromQuery] GetOrderListPaginatedQuery query)
        {
            var response = await Mediator.Send(query);
            return Ok(response);
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetOrderByIdAsync(
            [FromRoute] string orderId)
        {
            var response = await Mediator.Send(
                new GetMyOrderByIdQuery(orderId));

            return NewResult(response);
        }

        [HttpPost]
        public async Task<IActionResult> AddOrderAsync(
            AddOrderCommand command)
        {
            var response = await Mediator.Send(command);
            return NewResult(response);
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
    }
}
