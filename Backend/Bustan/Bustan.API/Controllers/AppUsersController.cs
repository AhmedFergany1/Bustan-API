using Bustan.API.Controllers.Base;
using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/v1/users")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AppUsersController : AppControllerBase
    {

        [HttpPut("{id}")]
        [Authorize(Roles = "User")]
        public async Task<IActionResult> UpdateUser(
            [FromRoute] string id, 
            [FromBody] UpdateAppUserCommand appUserCommand)
        {
            appUserCommand.Id = id;
            var result = await Mediator.Send(appUserCommand);
            return NewResult(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(new GetAppUserByIdQuery(id));
            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetAllUsers(
            [FromQuery] GetAppUserPaginatedQuery query)
        {
            query.IsBlocked = null;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/active")]
        public async Task<IActionResult> GetAllActiveUsers(
            [FromQuery] GetAppUserPaginatedQuery query)
        {
            query.IsBlocked = false;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/blocked")]
        public async Task<IActionResult> GetAllBlockedUsers(
            [FromQuery] GetAppUserPaginatedQuery query)
        {
            query.IsBlocked = true;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteAppUserCommand(id));
            return NewResult(result);
        }

        [HttpPatch("block/{id}")]
        public async Task<IActionResult> BlockUser([FromRoute] string id)
        {
            var result = await Mediator.Send
                (new BlockAndUnBlockAppUserByIdCommand(id, true));
            return NewResult(result);
        }

        [HttpPatch("unblock/{id}")]
        public async Task<IActionResult> UnBlockUser([FromRoute] string id)
        {
            var result = await Mediator.Send
                (new BlockAndUnBlockAppUserByIdCommand(id, false));
            return NewResult(result);
        }
    }
}
