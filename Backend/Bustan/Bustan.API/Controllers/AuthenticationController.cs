using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Features.Authentication.Queries.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/v1/auth")]
    [ApiController]
    public class AuthenticationController : AppControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> SignIn([FromBody]SignInCommand command)
        {
            var result = await Mediator.Send(command);

            return NewResult(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterAppUserCommand Command)
        {
            var result = await Mediator.Send(Command);
            return NewResult(result);
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailQuery query)
        {
            var result = await Mediator.Send(query);
            return NewResult(result);
        }
    }
}
