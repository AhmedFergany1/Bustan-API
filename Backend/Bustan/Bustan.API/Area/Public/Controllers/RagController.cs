using Bustan.API.Controllers.Base;
using Bustan.Application.AI.RAG.Models;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Public.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/rag")]
    public class RagController : AppControllerBase
    {
        [HttpPost("ask")]
        public async Task<IActionResult> Ask(
           [FromBody] AskRag query)
        {
            var response = await Mediator.Send(query);

            return NewResult(response);
        }
    }
}