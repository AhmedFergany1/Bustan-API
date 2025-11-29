using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Offers.Queries.Models;
using Bustan.Application.Features.Offers.Queries.Results;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Offers.Queries.Handlers
{
    public class OfferQueryHandler : ResponseHandler,
        IRequestHandler<GetOfferByIdQuery, Response<OfferDto>>,
        IRequestHandler<GetOfferListPaginatedQuery, PaginatedResult<OfferDto>>
    {
        private readonly IUnitOfWorkService _unit;

        public OfferQueryHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<OfferDto>> Handle(GetOfferByIdQuery request, CancellationToken cancellationToken)
        {
            var offerDto = await _unit.OfferService
                .GetOfferByIdAsync(request.Id);

            return Success(offerDto);
        }

        public Task<PaginatedResult<OfferDto>> Handle(GetOfferListPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginated = _unit.OfferService
                .GetOfferListPaginatedAsync(request);

            return paginated;
        }
    }
}
