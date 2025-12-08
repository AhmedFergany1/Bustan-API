using Bustan.API.Controllers.Base;
using Bustan.Application.Features.AppUsers.Command.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.User.Controllers
{
    [ApiController]
    [Area("User")]
    [Route("api/v1/[area]/profile")]
    [Authorize]
    public class ProfileController : AppControllerBase
    {
        [HttpPut]
        public async Task<IActionResult> UpdateUserProfile(
            [FromBody] UpdateAppUserCommand appUserCommand)
        {
            var result = await Mediator.Send(appUserCommand);
            return NewResult(result);
        }
    }
}
