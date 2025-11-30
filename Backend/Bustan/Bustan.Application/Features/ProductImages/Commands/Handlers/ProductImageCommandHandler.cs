using Bustan.Application.Common.Bases;
using Bustan.Application.Features.ProductImages.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.ProductImages.Commands.Handlers
{
    public class ProductImageCommandHandler : ResponseHandler,
        IRequestHandler<UploadProductImageCommand, Response<string>>,
        IRequestHandler<DeleteProductImageCommand, Response<string>>,
        IRequestHandler<UpdatePrimeProductImageCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public ProductImageCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(UploadProductImageCommand request, CancellationToken cancellationToken)
        {
            if(request.ImageUrl == null || request.ImageUrl.Length == 0)
                return BadRequest<string>("No file uploaded.");

            var productImageId = await _unit.ProductImageService
                .UploadProductImage(request);

            return Success(productImageId, "Product Image Added successfully");
        }

        public async Task<Response<string>> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
        {
            await _unit.ProductImageService
                .DeleteProductImage(request);

            return Deleted<string>("Image deleted successfully");
        }

        public async Task<Response<string>> Handle(UpdatePrimeProductImageCommand request, CancellationToken cancellationToken)
        {
           var imageId = await _unit.ProductImageService
                .UpdatePrimeProductImage(request);

            return Success(imageId, "Image Prime updated successfully");
        }
    }
}
