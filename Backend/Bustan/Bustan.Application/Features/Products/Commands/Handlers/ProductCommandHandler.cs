using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Products.Commands.Handlers
{
    public class ProductCommandHandler : ResponseHandler,
        IRequestHandler<AddProductCommand, Response<string>>,
        IRequestHandler<UpdateProductCommand, Response<string>>,
        IRequestHandler<DeleteProductCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unitOfWorkService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public ProductCommandHandler(
            IUnitOfWorkService unitOfWorkService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unitOfWorkService = unitOfWorkService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            var id = await _unitOfWorkService.ProductService.AddAsync(request);
            return Created(id, _stringLocalizer[SharedResourceKeys.ProductCreated]);
        }

        public async Task<Response<string>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWorkService.ProductService.UpdateAsync(request);
            return Success(request.Id, _stringLocalizer[SharedResourceKeys.ProductUpdated]);
        }

        public async Task<Response<string>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWorkService.ProductService.DeleteAsync(request.Id);
            return Deleted<string>(_stringLocalizer[SharedResourceKeys.ProductDeleted]);
        }
    }
}
