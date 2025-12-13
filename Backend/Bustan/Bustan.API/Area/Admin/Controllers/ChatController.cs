using Bustan.API.Controllers.Base;
using Bustan.Application.AI.Analysis.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/ai/chat/messages")]
    [Authorize(Roles = "Admin")]
    public class ChatController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> PostMessage(
            [FromBody] ProcessQuestionQuery question)
        {
            var response = await Mediator.Send(question);

            return NewResult(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages()
        {
            var reply = await Mediator.Send(new GetAdminMessagesQuery());

            return NewResult(reply);
        }

        [HttpDelete("{msgId}")]
        public async Task<IActionResult> DeleteMessages(
            [FromRoute] string msgId)
        {
            var reply = await Mediator.Send(
                new DeleteAdminMessageCommand(msgId));

            return NewResult(reply);
        }
    }
}
