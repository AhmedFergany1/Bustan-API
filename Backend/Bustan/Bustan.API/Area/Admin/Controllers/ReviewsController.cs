using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Features.Reviews.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/reviews")]
    [Authorize(Roles = "Admin")]
    public class ReviewsController : AppControllerBase
    {
        [HttpGet("paginated")]
        public async Task<IActionResult> GetReviewsPaginated(
            [FromQuery] GetAdminReviewsPaginatedQuery query)
        {
            var result = await Mediator.Send(query);

            return Ok(result);
        }

        [HttpGet("{reviewId}")]
        public async Task<IActionResult> GetReviewDetails(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new GetAdminReviewDetailsQuery(reviewId));

            return NewResult(result);
        }

        [HttpPut("{reviewId}/approve")]
        public async Task<IActionResult> ApproveReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new ApproveReviewCommand(reviewId));

            return NewResult(result);
        }

        [HttpPut("{reviewId}/reject")]
        public async Task<IActionResult> RejectReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new RejectReviewCommand(reviewId));

            return NewResult(result);
        }

        [HttpPut("{reviewId}/hide")]
        public async Task<IActionResult> HideReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new HideReviewCommand(reviewId));

            return NewResult(result);
        }

        [HttpDelete("{reviewId}")]
        public async Task<IActionResult> SoftDeleteReview(
            [FromRoute] string reviewId)
        {
            var result = await Mediator.Send(
                new SoftDeleteReviewCommand(reviewId));

            return NewResult(result);
        }

        //[HttpDelete("{reviewId}")]
        //public async Task<IActionResult> DeleteReview(
        //    [FromRoute] string reviewId)
        //{
        //    var result = await Mediator.Send(
        //        new DeleteReviewCommand(reviewId));

        //    return NewResult(result);
        //}
    }
}
