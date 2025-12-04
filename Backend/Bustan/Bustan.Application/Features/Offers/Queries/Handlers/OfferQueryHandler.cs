using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.Offers.Queries.Models;
using Bustan.Application.Features.Offers.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using MediatR;

namespace Bustan.Application.Features.Offers.Queries.Handlers
{
    public class OfferQueryHandler : ResponseHandler,
        IRequestHandler<GetOfferByIdQuery, Response<OfferDto>>,
        IRequestHandler<GetOfferListPaginatedQuery, PaginatedResult<OfferDto>>
    {
        private readonly IOfferService _offerService;

        public OfferQueryHandler(IOfferService offerService)
        {
            _offerService = offerService;
        }
        public async Task<Response<OfferDto>> Handle(GetOfferByIdQuery request, CancellationToken cancellationToken)
        {
            var offerDto = await _offerService
                .GetOfferByIdAsync(request.Id);

            return Success(offerDto);
        }

        public Task<PaginatedResult<OfferDto>> Handle(GetOfferListPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginated = _offerService
                .GetOfferListPaginatedAsync(request);

            return paginated;
        }
    }
}
