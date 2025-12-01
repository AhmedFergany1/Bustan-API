using Bustan.API.Controllers.Base;
using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Features.WishListProducts.Queries.Models;
using Bustan.Application.Features.WishLists.Commands.Models;
using Bustan.Application.Features.WishLists.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bustan.API.Controllers
{
    [Route("api/v1/wishlist")]
    [ApiController]
    [Authorize]
    public class WishListProductsController : AppControllerBase
    {
        [HttpGet("products/paginated")]
        public async Task<IActionResult> GetAllWishListProducts([FromQuery] GetWishListProductsPaginatedByUserIdQuery command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            command.AppUserId = userId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpGet("products/clear")]
        public async Task<IActionResult> ClearWishListProducts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new ClearWishListByUserIdCommand(userId));
            return NewResult(result);
        }

        [HttpGet("products/{productId}/exists")]
        public async Task<IActionResult> IsProductExistsInWishList([FromRoute] string productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new CheckProductInWishlistQuery(userId, productId));
            return NewResult(result);
        }

        [HttpPost("products")]
        public async Task<IActionResult> AddProductToWishList([FromBody] AddWishListProductCommand command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            command.AppUserId = userId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("products/{ProductId}")]
        public async Task<IActionResult> DeleteProductFromWishList([FromRoute] string productId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new DeleteWishListProductCommand(productId, userId));
            return NewResult(result);
        }
    }
}
