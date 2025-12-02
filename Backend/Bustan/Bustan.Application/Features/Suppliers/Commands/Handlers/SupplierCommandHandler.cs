using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Suppliers.Commands.Handlers
{
    public class SupplierCommandHandler : ResponseHandler,
        IRequestHandler<AddSupplierCommand, Response<string>>,
        IRequestHandler<UpdateSupplierCommand, Response<string>>,
        IRequestHandler<DeleteSupplierCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public SupplierCommandHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(AddSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplierId = await _unit.SupplierService.AddSupplierAsync(request);

            return Created(supplierId, _stringLocalizer[SharedResourceKeys.SupplierAdded]);
        }

        public async Task<Response<string>> Handle(UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            await _unit.SupplierService.UpdateSupplierAsync(request);

            return Success(request.Id, _stringLocalizer[SharedResourceKeys.SupplierUpdated]);
        }

        public async Task<Response<string>> Handle(DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            await _unit.SupplierService.DeleteSupplierAsync(request.Id);

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.SupplierDeleted]);
        }
    }
}
