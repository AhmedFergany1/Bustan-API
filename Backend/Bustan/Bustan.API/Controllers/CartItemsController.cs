using Bustan.API.Controllers.Base;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Features.CartItems.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bustan.API.Controllers
{
    [Route("api/v1/cart")]
    [ApiController]
    [Authorize]
    public class CartItemsController : AppControllerBase
    {
        [HttpGet("items/{productId}/exists")]
        public async Task<IActionResult> IsCartItemExists([FromRoute] string productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new CheckProductInCartItemQuery(userId, productId));
            return NewResult(result);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddCartItem([FromBody] AddCartItemCommand command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            command.AppUserId = userId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("items/{productId}")]
        public async Task<IActionResult> UpdateCartItem([FromRoute]string productId, [FromBody] UpdateCartItemCommand command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            command.AppUserId = userId;

            command.ItemId = productId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("items/{productId}")]
        public async Task<IActionResult> DeleteCartItem([FromRoute]string productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new DeleteCartItemCommand(userId, productId));
            return NewResult(result);
        }
    }
}
