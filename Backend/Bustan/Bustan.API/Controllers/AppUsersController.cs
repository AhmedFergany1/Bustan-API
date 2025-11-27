using Bustan.API.Controllers.Base;
using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppUsersController : AppControllerBase
    {

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetAppUserByIdQuery(id));
            return NewResult(result);
        }

        [HttpGet("paginated")]
        public async Task<IActionResult> GetAll([FromQuery] GetAppUserPaginatedQuery query)
        {
            query.IsBlocked = null;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/active")]
        public async Task<IActionResult> GetAllActive([FromQuery] GetAppUserPaginatedQuery query)
        {
            query.IsBlocked = false;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/blocked")]
        public async Task<IActionResult> GetAllBlocked([FromQuery] GetAppUserPaginatedQuery query)
        {
            query.IsBlocked = true;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddAppUserCommand appUserCommand)
        {
            var result = await Mediator.Send(appUserCommand);
            return NewResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromRoute] string id, [FromBody] UpdateAppUserCommand appUserCommand)
        {
            appUserCommand.Id = id;
            var result = await Mediator.Send(appUserCommand);
            return NewResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteAppUserCommand(id));
            return NewResult(result);
        }

        [HttpPatch("block/{id}")]
        public async Task<IActionResult> Block([FromRoute] string id)
        {
            var result = await Mediator.Send
                (new BlockAndUnBlockAppUserByIdCommand(id, true));
            return NewResult(result);
        }

        [HttpPatch("unblock/{id}")]
        public async Task<IActionResult> UnBlock([FromRoute] string id)
        {
            var result = await Mediator.Send
                (new BlockAndUnBlockAppUserByIdCommand(id, false));
            return NewResult(result);
        }
    }
}
