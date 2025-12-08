using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Contacts.Commands.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Public.Controllers
{
    [ApiController]
    [Area("Public")]
    [Route("api/v1/[area]/contact")]
    [AllowAnonymous]
    public class ContactController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> SendContactMail(
            [FromBody] SendContactMessageCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }
    }
}
