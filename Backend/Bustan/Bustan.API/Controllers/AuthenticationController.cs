using Bustan.API.Controllers.Base;
using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.Authentication.Commands.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/auth")]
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
        public async Task<IActionResult> Register([FromBody] AddAppUserCommand appUserCommand)
        {
            var result = await Mediator.Send(appUserCommand);
            return NewResult(result);
        }
    }
}
