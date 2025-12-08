using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Features.Authentication.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Public.Controllers
{
    [ApiController]
    [Area("Public")]
    [Route("api/v1/[area]/auth")]
    [AllowAnonymous]
    public class AuthController : AppControllerBase
    {
        [HttpPost("login")]
        public async Task<IActionResult> SignIn(
            [FromBody] SignInCommand command)
        {
            var result = await Mediator.Send(command);

            return NewResult(result);
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(
            [FromBody] RegisterAppUserCommand Command)
        {
            var result = await Mediator.Send(Command);
            return NewResult(result);
        }

        [HttpGet("confirm-email")]
        public async Task<IActionResult> ConfirmEmail(
            [FromQuery] ConfirmEmailQuery query)
        {
            var result = await Mediator.Send(query);
            return NewResult(result);
        }

        [HttpPost("resend-confirmation")]
        public async Task<IActionResult> ResendConfirmation(
            [FromBody] ResendConfirmationRequestCommand req)
        {
            var result = await Mediator.Send(req);
            return NewResult(result);
        }
    }
}
