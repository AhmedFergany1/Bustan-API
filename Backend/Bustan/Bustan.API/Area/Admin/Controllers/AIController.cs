using Bustan.API.Controllers.Base;
using Bustan.Application.AI.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/ai")]
    [Authorize(Roles = "Admin")]
    public class AIController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AskAI(
            [FromBody] ProcessQuestionQuery question)
        {
            var response = await Mediator.Send(question);

            return NewResult(response);
        }
    }
}
