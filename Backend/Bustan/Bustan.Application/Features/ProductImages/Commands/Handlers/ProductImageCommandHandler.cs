using Bustan.Application.Common.Bases;
using Bustan.Application.Features.ProductImages.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.ProductImages.Commands.Handlers
{
    public class ProductImageCommandHandler : ResponseHandler,
        IRequestHandler<UploadProductImageCommand, Response<string>>,
        IRequestHandler<DeleteProductImageCommand, Response<string>>,
        IRequestHandler<UpdatePrimeProductImageCommand, Response<string>>
    {
        private readonly IProductImageService _productImageService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public ProductImageCommandHandler(
            IProductImageService productImageService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _productImageService = productImageService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(UploadProductImageCommand request, CancellationToken cancellationToken)
        {
            if(request.File == null || request.File.Length == 0)
                return BadRequest<string>(_stringLocalizer[SharedResourceKeys.NoImageUploaded]);

            var productImageId = await _productImageService
                .UploadProductImage(request);

            return Success(productImageId, _stringLocalizer[SharedResourceKeys.ProductImageAdded]);
        }

        public async Task<Response<string>> Handle(DeleteProductImageCommand request, CancellationToken cancellationToken)
        {
            await _productImageService
                .DeleteProductImage(request);

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.ProductImageDeleted]);
        }

        public async Task<Response<string>> Handle(UpdatePrimeProductImageCommand request, CancellationToken cancellationToken)
        {
           var imageId = await _productImageService
                .UpdatePrimeProductImage(request);

            return Success(imageId, _stringLocalizer[SharedResourceKeys.ImagePrimeUpdated]);
        }
    }
}
