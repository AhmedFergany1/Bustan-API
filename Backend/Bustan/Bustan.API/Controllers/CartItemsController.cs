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
        public async Task<IActionResult> IsCartItemExists(
            [FromRoute] string productId)
        {
            var result = await Mediator.Send(
                new CheckProductInCartItemQuery(productId));

            return NewResult(result);
        }

        [HttpPost("items")]
        public async Task<IActionResult> AddCartItem([FromBody] AddCartItemCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("items/{ItemId}")]
        public async Task<IActionResult> UpdateCartItem(
            [FromRoute]string ItemId,
            [FromBody] UpdateCartItemCommand command)
        {
            command.ItemId = ItemId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("items/{ItemId}")]
        public async Task<IActionResult> DeleteCartItem(
            [FromRoute]string ItemId)
        {
            var result = await Mediator.Send(
                new DeleteCartItemCommand(ItemId));
            return NewResult(result);
        }
    }
}
