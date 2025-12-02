using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Suppliers.Queries.Models;
using Bustan.Application.Features.Suppliers.Queries.Results;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Suppliers.Queries.Handlers
{
    public class SupplierQueryHandler : ResponseHandler,
        IRequestHandler<GetSupplierByIdQuery, Response<SupplierDto>>,
        IRequestHandler<GetSupplierListPaginatedQuery, PaginatedResult<SupplierDto>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public SupplierQueryHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<SupplierDto>> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _unit.SupplierService
                .GetByIdAsync(request.Id);

            if (supplier is null)
                return NotFound<SupplierDto>(_stringLocalizer[SharedResourceKeys.SupplierNotFound]);
            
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
