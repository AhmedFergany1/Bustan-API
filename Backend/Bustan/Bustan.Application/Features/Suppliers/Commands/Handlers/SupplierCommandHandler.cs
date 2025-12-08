using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Suppliers.Commands.Handlers
{
    public class SupplierCommandHandler : ResponseHandler,
        IRequestHandler<AddSupplierCommand, Response<string>>,
        IRequestHandler<UpdateSupplierCommand, Response<string>>,
        IRequestHandler<DeleteSupplierCommand, Response<string>>,
        IRequestHandler<SoftDeleteSupplierCommand, Response<string>>
    {
        private readonly ISupplierService _supplierService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public SupplierCommandHandler(
            ISupplierService supplierService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _supplierService = supplierService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(
            AddSupplierCommand request, CancellationToken cancellationToken)
        {
            var supplierId = await _supplierService.AddSupplierAsync(request);

            return Created(supplierId, 
                _stringLocalizer[SharedResourceKeys.SupplierAdded]);
        }

        public async Task<Response<string>> Handle(
            UpdateSupplierCommand request, CancellationToken cancellationToken)
        {
            await _supplierService.UpdateSupplierAsync(request);

            return Success(request.Id, _stringLocalizer
                [SharedResourceKeys.SupplierUpdated]);
        }

        public async Task<Response<string>> Handle(
            DeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            await _supplierService.DeleteSupplierAsync(request.Id);

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.SupplierDeleted]);
        }

        public async Task<Response<string>> Handle(
            SoftDeleteSupplierCommand request, CancellationToken cancellationToken)
        {
            await _supplierService.SoftDeleteSupplierAsync(request.Id);

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.SupplierDeleted]);
        }
    }
}
