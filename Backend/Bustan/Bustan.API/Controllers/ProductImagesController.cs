using Bustan.API.Controllers.Base;
using Bustan.Application.Features.ProductImages.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace Bustan.API.Controllers
{
    [Route("api/v1/products")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ProductImagesController : AppControllerBase
    {
        private readonly IProductImageService productImageService;

        public ProductImagesController(IProductImageService productImageService)
        {
            this.productImageService = productImageService;
        }

        //[HttpPost("{productId}/images")]
        //public async Task<IActionResult> AddImage(
        //    [FromRoute] string productId, [FromForm] UploadProductImageCommand command)
        //{
        //    command.ProductId = productId;

        //    var result = await Mediator.Send(command);
        //    return NewResult(result);
        //}

        //[HttpDelete("{productId}/images/{imageId}")]
        //public async Task<IActionResult> DeleteImage(
        //    [FromRoute]string productId, [FromRoute]string imageId)
        //{
        //    var result = await Mediator.Send(
        //        new DeleteProductImageCommand(productId, imageId));

        //    return NewResult(result);
        //}

        //[HttpPatch("{productId}/images/{imageId}")]
        //public async Task<IActionResult> UpdateImagePrime(
        //    [FromRoute]string productId, [FromRoute]string imageId,
        //    [FromBody]UpdatePrimeProductImageCommand command)
        //{
        //    command.ProductId = productId;
        //    command.ImageId = imageId;

        //    var result = await Mediator.Send(command);
        //    return NewResult(result);
        //}

        [HttpGet("test-fake-image")]
        public async Task<IActionResult> TestFakeImage()
        {
            var fakeImageContent = "Fake image content for testing";
            var stream = new MemoryStream(Encoding.UTF8.GetBytes(fakeImageContent));

            IFormFile fakeFile = new FormFile(stream, 0, stream.Length, "ImageFile", "test.jpg")
            {
                Headers = new HeaderDictionary(),
                ContentType = "image/jpeg"
            };

            var command = new UploadProductImageCommand
            {
                ProductId = "665ca51a-149d-4e9e-a9d5-c99827826af8",
                File = fakeFile,
                IsPrimary = true
            };

            var imageId = await productImageService
                .UploadProductImage(command);

            return Ok($"Fake image added with id: {imageId}");
        }

    }
}
