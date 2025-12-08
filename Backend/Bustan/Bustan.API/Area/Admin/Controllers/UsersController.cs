using Bustan.API.Controllers.Base;
using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/users")]
    [Authorize(Roles = "Admin")]
    public class UsersController : AppControllerBase
    {
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetAppUserByIdQuery(id));
            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetUsersPaginated(
            [FromQuery] GetUsersPaginatedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/active")]
        public async Task<IActionResult> GetActiveUsersPaginated(
            [FromQuery] GetActiveUsersPaginatedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/blocked")]
        public async Task<IActionResult> GetBlockedUsersPaginated(
            [FromQuery] GetBlockedUsersPaginatedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpPatch("block/{userId}")]
        public async Task<IActionResult> BlockUser([FromRoute] string userId)
        {
            var result = await Mediator.Send
                (new BlockAndUnBlockAppUserByIdCommand(userId, true));
            return NewResult(result);
        }

        [HttpPatch("unblock/{userId}")]
        public async Task<IActionResult> UnBlockUser([FromRoute] string userId)
        {
            var result = await Mediator.Send
                (new BlockAndUnBlockAppUserByIdCommand(userId, false));
            return NewResult(result);
        }

        [HttpDelete("{userId}")]
        public async Task<IActionResult> SoftDeleteUser(
            [FromRoute] string userId)
        {
            var result = await Mediator.Send(
                new SoftDeleteAppUserCommand(userId));

            return NewResult(result);
        }
        //[HttpDelete("{userId}")]
        //public async Task<IActionResult> DeleteUser([FromRoute] string userId)
        //{
        //    var result = await Mediator.Send(new DeleteAppUserCommand(userId));
        //    return NewResult(result);
        //}
    }
}
