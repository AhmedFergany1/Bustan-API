using Bustan.API.Controllers.Base;
using Bustan.Application.Features.OfferProducts.Commands.Models;
using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Features.Offers.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Controllers
{
    [Route("api/v1/offers")]
    [ApiController]
    public class OffersController : AppControllerBase
    {
        [HttpGet("paginated")]
        public async Task<IActionResult> GetAllOffers([FromQuery] GetOfferListPaginatedQuery query)
        {
            query.IsActive = null;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/active")]
        public async Task<IActionResult> GetActiveOffers([FromQuery] GetOfferListPaginatedQuery query)
        {
            query.IsActive = true;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("paginated/expired")]
        public async Task<IActionResult> GetExpiredOffers([FromQuery] GetOfferListPaginatedQuery query)
        {
            query.IsActive = false;
            var result = await Mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOfferById([FromRoute] string id)
        {
            var result = await Mediator.Send(new GetOfferByIdQuery(id));
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> AddOffer([FromBody] AddOfferCommand command)
        {
            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOffer([FromRoute] string id, [FromBody] UpdateOfferCommand command)
        {
            command.Id = id;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPatch("{id}/extend")]
        public async Task<IActionResult> ExtendDateOffer([FromRoute] string id, [FromBody] ExtendOfferEndDateCommand command)
        {
            command.Id = id;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOffer([FromRoute] string id)
        {
            var result = await Mediator.Send(new DeleteOfferCommand(id));
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("{offerId}/products")]
        public async Task<IActionResult> AssignProductsToOffer([FromRoute] string offerId,
            [FromBody] AddProductsToOfferCommand command)
        {
            command.OfferId = offerId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{offerId}/products/{productId}")]
        public async Task<IActionResult> DeleteProductFromOffer([FromRoute] string offerId,
            [FromRoute] string productId)
        {
            var result = await Mediator.Send(new DeleteProductFromOfferCommand(offerId, productId));
            return NewResult(result);
        }
    }
}
