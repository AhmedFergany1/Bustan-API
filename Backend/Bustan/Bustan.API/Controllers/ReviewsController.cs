using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Features.Reviews.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class ReviewsController : AppControllerBase
    {
        [Authorize]
        [HttpPost("reviews")]
        public async Task<IActionResult> AddReview(
            [FromBody] AddReviewCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("admin/reviews/{reviewId}/approve")]
        public async Task<IActionResult> ApproveReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new ApproveReviewCommand(reviewId));

            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("admin/reviews/{reviewId}/reject")]
        public async Task<IActionResult> RejectReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new RejectReviewCommand(reviewId));

            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("admin/reviews/{reviewId}/hide")]
        public async Task<IActionResult> HideReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new HideReviewCommand(reviewId));

            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("admin/reviews/{reviewId}")]
        public async Task<IActionResult> DeleteReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new DeleteReviewCommand(reviewId));

            return NewResult(result);
        }

        [Authorize]
        [HttpPut("reviews/{reviewId}")]
        public async Task<IActionResult> EditReview(
            [FromRoute] string reviewId,
            [FromBody] EditReviewCommand command)
        {
            command.ReviewId = reviewId;
            var result = await Mediator.Send(command);

            return NewResult(result);
        }

        [HttpGet("admin/reviews/paginated")]
        public async Task<IActionResult> GetAllReviewsPaginated(
            [FromQuery] GetAdminReviewsPaginatedQuery query)
        {
            var result = await Mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("admin/reviews/{reviewId}")]
        public async Task<IActionResult> GetAllReviewsPaginated(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new GetAdminReviewDetailsQuery(reviewId));

            return NewResult(result);
        }
    }
}
