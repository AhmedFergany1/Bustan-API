using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Contacts.Commands.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/v1/contacts")]
    [ApiController]
    public class ContactsController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> SendContactMail(
            [FromBody]SendContactMessageCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }
    }
}
