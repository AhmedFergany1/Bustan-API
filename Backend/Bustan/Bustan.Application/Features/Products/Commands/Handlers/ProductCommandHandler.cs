using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Products.Commands.Handlers
{
    public class ProductCommandHandler : ResponseHandler,
        IRequestHandler<AddProductCommand, Response<string>>,
        IRequestHandler<UpdateProductCommand, Response<string>>,
        IRequestHandler<DeleteProductCommand, Response<string>>,
        IRequestHandler<SoftDeleteProductCommand, Response<string>>,
        IRequestHandler<UpdateProductNameCommand, Response<string>>
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public ProductCommandHandler(
            IProductService productService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _productService = productService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(
            AddProductCommand request, CancellationToken cancellationToken)
        {
            var id = await _productService.AddAsync(request);

            return Created(id, 
                _stringLocalizer[SharedResourceKeys.ProductCreated]);
        }

        public async Task<Response<string>> Handle(
            UpdateProductCommand request, CancellationToken cancellationToken)
        {
            await _productService.UpdateAsync(request);

            return Success(request.Id, 
                _stringLocalizer[SharedResourceKeys.ProductUpdated]);
        }

        public async Task<Response<string>> Handle(
            DeleteProductCommand request, CancellationToken cancellationToken)
        {
            await _productService.DeleteAsync(request.Id);

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.ProductDeleted]);
        }

        public async Task<Response<string>> Handle(
            SoftDeleteProductCommand request, CancellationToken cancellationToken)
        {
            await _productService.SoftDeleteAsync(request.Id);

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.ProductDeleted]);
        }

        public async Task<Response<string>> Handle(
            UpdateProductNameCommand request, CancellationToken cancellationToken)
        {
            var productId = await _productService
                .UpdateProductNameAsync(request);

            return Success(productId,
                _stringLocalizer[SharedResourceKeys.DataDeletedSuccessfully]);
        }
    }
}
