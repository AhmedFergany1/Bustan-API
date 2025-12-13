using Bustan.API.Controllers.Base;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Features.CartItems.Queries.Models;
using Bustan.Application.Features.Carts.Commands.Models;
using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.User.Controllers
{
    [ApiController]
    [Area("User")]
    [Route("api/v1/[area]/cart/items")]
    [Authorize]
    public class CartController : AppControllerBase
    {
        [HttpGet("{itemId}")]
        public async Task<IActionResult> GetProductFromCart(
            [FromRoute] string itemId)
        {
            var result = await Mediator.Send(
                new GetProductDetailsCartQuery(itemId));

            return NewResult(result);
        }
        [HttpGet("paginated")]
        public async Task<IActionResult> GetItemsInCartPaginated(
            [FromQuery] GetCartItemsPaginatedByUserId command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpGet("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var result = await Mediator.Send(new ClearCartByUserId());
            return NewResult(result);
        }

        [HttpGet("{productId}/exists")]
        public async Task<IActionResult> IsProductExistsInCart(
            [FromRoute] string productId)
        {
            var result = await Mediator.Send(
                new CheckProductInCartItemQuery(productId));

            return NewResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddCartItem(
            [FromBody] AddCartItemCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("{itemId}")]
        public async Task<IActionResult> UpdateCartItem(
            [FromRoute] string itemId,
            [FromBody] UpdateCartItemCommand command)
        {
            command.ItemId = itemId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("{itemId}")]
        public async Task<IActionResult> DeleteCartItem(
            [FromRoute] string itemId)
        {
            var result = await Mediator.Send(
                new DeleteCartItemCommand(itemId));
            return NewResult(result);
        }

    }
}
