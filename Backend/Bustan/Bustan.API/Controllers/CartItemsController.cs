using Bustan.API.Controllers.Base;
using Bustan.Application.Features.CartItems.Commands.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartItemsController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddCartItemCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromRoute]string id, [FromBody] UpdateCartItemCommand command)
        {
            command.Id = id;
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]string id)
        {
            var result = await Mediator.Send(new DeleteCartItemCommand(id));
            return NewResult(result);
        }
    }
}
