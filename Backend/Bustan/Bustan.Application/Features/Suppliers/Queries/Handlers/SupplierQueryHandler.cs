using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Suppliers.Queries.Models;
using Bustan.Application.Features.Suppliers.Queries.Results;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Queries.Handlers
{
    public class SupplierQueryHandler : ResponseHandler,
        IRequestHandler<GetSupplierByIdQuery, Response<SupplierDto>>,
        IRequestHandler<GetSupplierListPaginatedQuery, PaginatedResult<SupplierDto>>
    {
        private readonly IUnitOfWorkService _unit;

        public SupplierQueryHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<SupplierDto>> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _unit.SupplierService
                .GetByIdAsync(request.Id);

            if (supplier is null)
                return NotFound<SupplierDto>($"Supplier with id ({request.Id}) not found");
            
            return Success(supplier);
        }

        public Task<PaginatedResult<SupplierDto>> Handle(GetSupplierListPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginatedSuppliers = _unit.SupplierService
                .GetSupplierDtoPaginatedResponse(request);

            return paginatedSuppliers;
        }
    }
}
