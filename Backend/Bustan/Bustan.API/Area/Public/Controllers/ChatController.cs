using Bustan.API.Controllers.Base;
using Bustan.Application.AI.RAG.Models;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Public.Controllers
{
    [ApiController]
    [Area("Public")]
    [Route("api/v1/[area]/ai/chat/messages")]
    public class ChatController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Ask([FromBody] AskRag query)
        {
            var response = await Mediator.Send(query);

            return NewResult(response);
        }
    }
}