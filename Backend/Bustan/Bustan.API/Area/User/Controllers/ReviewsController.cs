using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Reviews.Commands.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.User.Controllers
{
    [ApiController]
    [Area("User")]
    [Route("api/v1/[area]/reviews")]
    [Authorize]
    public class ReviewsController : AppControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> AddReview(
            [FromBody] AddReviewCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("{reviewId}")]
        public async Task<IActionResult> EditReview(
            [FromRoute] string reviewId,
            [FromBody] EditReviewCommand command)
        {
            command.ReviewId = reviewId;
            var result = await Mediator.Send(command);

            return NewResult(result);
        }
    }
}
