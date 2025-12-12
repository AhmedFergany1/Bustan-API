using Bustan.API.Controllers.Base;
using Bustan.Application.AI.RAG.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.User.Controllers
{
    [ApiController]
    [Area("User")]
    [Route("api/v1/[area]/ai/chat")]
    [Authorize(Roles = "User")]
    public class ChatController : AppControllerBase
    {
        [HttpPost("message")]
        public async Task<IActionResult> PostMessage(
            [FromBody] SendChatMessageQuery msg)
        {
            var reply = await Mediator.Send(msg);

            return NewResult(reply);
        }

        [HttpGet("messages")]
        public async Task<IActionResult> GetMessages()
        {
            var reply = await Mediator.Send(new GetUserChatMessageQuery());

            return NewResult(reply);
        }

        [HttpDelete("message/{msgId}")]
        public async Task<IActionResult> DeleteMessages(
            [FromRoute]string msgId)
        {
            var reply = await Mediator.Send(
                new DeleteUserMessageCommand(msgId));

            return NewResult(reply);
        }

    }
}
