using Bustan.API.Controllers.Base;
using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Bustan.Application.Features.WishLists.Commands.Models;
using Bustan.Application.Features.WishLists.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.User.Controllers
{
    [ApiController]
    [Area("User")]
    [Route("api/v1/[area]/wishlist/items")]
    [Authorize]
    public class WishlistController : AppControllerBase
    {
        [HttpGet("{itemId}")]
        public async Task<IActionResult> GetProductFromWishList(
            [FromRoute] string itemId)
        {
            var result = await Mediator.Send(
                new GetProductDetailsWishQuery(itemId));

            return NewResult(result);
        }
        [HttpGet("paginated")]
        public async Task<IActionResult> GetWishListProductsPaginated(
            [FromQuery] GetWishListProductsPaginatedQuery command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpGet("clear")]
        public async Task<IActionResult> ClearWishListProducts()
        {
            var result = await Mediator.Send(
                new ClearWishListByUserIdCommand());
            return NewResult(result);
        }

        [HttpGet("{productId}/exists")]
        public async Task<IActionResult> IsProductExistsInWishList(
            [FromRoute] string productId)
        {
            var result = await Mediator.Send(
                new CheckProductInWishlistQuery(productId));
            return NewResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddProductToWishList(
            [FromBody] AddWishListProductCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("{itemId}")]
        public async Task<IActionResult> DeleteProductFromWishList(
            [FromRoute] string itemId)
        {
            var result = await Mediator.Send(
                new DeleteWishListProductCommand(itemId));

            return NewResult(result);
        }
    }
}
