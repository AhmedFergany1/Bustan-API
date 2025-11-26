using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Products.Commands.Handlers
{
    public class ProductCommandHandler : ResponseHandler,
        IRequestHandler<AddProductCommand, Response<string>>,
        IRequestHandler<UpdateProductCommand, Response<string>>,
        IRequestHandler<DeleteProductCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unitOfWorkService;

        public ProductCommandHandler(IUnitOfWorkService unitOfWorkService)
        {
            _unitOfWorkService = unitOfWorkService;
        }
        public async Task<Response<string>> Handle(AddProductCommand request, CancellationToken cancellationToken)
        {
            var id = await _unitOfWorkService.ProductService.AddAsync(request);
            return Created(id, "Product Created Successfully");
        }

        public async Task<Response<string>> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWorkService.ProductService.UpdateAsync(request);
            return Success(request.Id, "Product Updated Successfully");
        }

        public async Task<Response<string>> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWorkService.ProductService.DeleteAsync(request.Id);
            return Deleted<string>("Product Deleted Successfully");
        }
    }
}
