using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Carts.Commands.Models;
using Bustan.Application.Features.Carts.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bustan.API.Controllers
{
    [Route("api/v1/cart")]
    [ApiController]
    [Authorize]
    public class CartController : AppControllerBase
    {
        [HttpGet("paginated")]
        public async Task<IActionResult> GetCartItems([FromQuery]GetCartItemsPaginatedByUserId command)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            command.UserId = userId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpGet("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var result = await Mediator.Send(new ClearCartByUserId(userId));
            return NewResult(result);
        }
    }
}
