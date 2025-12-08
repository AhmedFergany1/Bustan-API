using Bustan.API.Controllers.Base;
using Bustan.Application.Features.ProductImages.Commands.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/products")]
    [Authorize(Roles = "Admin")]
    public class ProductImagesController : AppControllerBase
    {
        [HttpPost("{productId}/images")]
        public async Task<IActionResult> AddImage([FromRoute] string productId,
            [FromForm] UploadProductImageCommand command)
        {
            command.ProductId = productId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpPatch("{productId}/images/{imageId}")]
        public async Task<IActionResult> UpdateImagePrime(
            [FromRoute] string productId, [FromRoute] string imageId,
            [FromBody] UpdatePrimeProductImageCommand command)
        {
            command.ProductId = productId;
            command.ImageId = imageId;

            var result = await Mediator.Send(command);
            return NewResult(result);
        }

        [HttpDelete("{productId}/images/{imageId}")]
        public async Task<IActionResult> DeleteImage(
            [FromRoute] string productId, [FromRoute] string imageId)
        {
            var result = await Mediator.Send(
                new DeleteProductImageCommand(productId, imageId));

            return NewResult(result);
        }
    }
}
