using Bustan.API.Controllers.Base;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Features.CartItems.Queries.Models;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bustan.API.Controllers
{
    [Route("api/cart")]
    [ApiController]
    public class CartItemsController : AppControllerBase
    {
        [HttpGet("items/{productId}/exists")]
        public async Task<IActionResult> Exists([FromRoute] string productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new CheckProductInCartItemQuery(userId, productId));
            return NewResult(result);
        }

        [HttpPost("items")]
        public async Task<IActionResult> Post([FromBody] AddCartItemCommand command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            command.AppUserId = userId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("items/{productId}")]
        public async Task<IActionResult> Put([FromRoute]string productId, [FromBody] UpdateCartItemCommand command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            command.AppUserId = userId;

            command.ItemId = productId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("items/{productId}")]
        public async Task<IActionResult> Delete([FromRoute]string productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new DeleteCartItemCommand(userId, productId));
            return NewResult(result);
        }
    }
}
