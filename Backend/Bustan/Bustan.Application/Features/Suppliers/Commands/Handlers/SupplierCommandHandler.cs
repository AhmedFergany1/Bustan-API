using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Commands.Handlers
{
    public class SupplierCommandHandler : ResponseHandler,
        IRequestHandler<AddSupplierCommand, Response<string>>,
        IRequestHandler<UpdateSupplierCommand, Response<string>>,
        IRequestHandler<DeleteSupplierCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public SupplierCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(AddSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplierId = await _unit.SupplierService.AddSupplierAsync(request);

            return Created(supplierId, "Supplier Created Successfully");
        }

        public async Task<Response<string>> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            await _unit.SupplierService.UpdateSupplierAsync(request);

            return Success(request.Id, "Supplier Updated Successfully");
        }

        public async Task<Response<string>> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            await _unit.SupplierService.DeleteSupplierAsync(request.Id);

            return Deleted<string>("Supplier Deleted Successfully");
        }
    }
}
