using Bustan.API.Controllers.Base;
using Bustan.Application.Features.OfferProducts.Commands.Models;
using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Features.Offers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/offers")]
    [Authorize(Roles = "Admin")]
    public class OffersController : AppControllerBase
    {
        // Active , Expired , ComingSoon , All
        [HttpGet("paginated")]
        public async Task<IActionResult> GetOffersPaginated(
            [FromQuery] GetOfferListPaginatedQuery query)
        {
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOfferById([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetOfferByIdQuery(id));
            return NewResult(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddOffer(
            [FromBody] AddOfferCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPost("{offerId}/products")]
        public async Task<IActionResult> AssignProductsToOffer(
            [FromRoute] string offerId,
            [FromBody] AddProductsToOfferCommand command)
        {
            command.OfferId = offerId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOffer(
            [FromRoute] string id, [FromBody] UpdateOfferCommand command)
        {
            command.Id = id;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPatch("{id}/extend")]
        public async Task<IActionResult> ExtendDateOffer(
            [FromRoute] string id, [FromBody] ExtendOfferEndDateCommand command)
        {
            command.Id = id;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDeleteOffer(
            [FromRoute] string id)
        {
            var result = await Mediator.Send(new SoftDeleteOfferCommand(id));
            return NewResult(result);
        }

        //[HttpDelete("{id}")]
        //public async Task<IActionResult> DeleteOffer(
        //    [FromRoute] string id)
        //{
        //    var result = await Mediator.Send(new DeleteOfferCommand(id));
        //    return NewResult(result);
        //}

        [HttpDelete("{offerId}/products/{productId}")]
        public async Task<IActionResult> DeleteProductFromOffer(
            [FromRoute] string offerId,
            [FromRoute] string productId)
        {
            var result = await Mediator.Send(
                new DeleteProductFromOfferCommand(offerId, productId));
            return NewResult(result);
        }
    }
}
