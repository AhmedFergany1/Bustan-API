using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishLists.Queries.Models;
using Bustan.Application.Features.WishLists.Queries.Results;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.WishLists.Queries.Handlers
{
    public class WishListsQueryHandler : ResponseHandler,
        IRequestHandler<GetWishListProductsPaginatedByUserIdQuery, Response<WishListProductsDto>>
    {
        private readonly IUnitOfWorkService _unit;

        public WishListsQueryHandler(IUnitOfWorkService unit) 
        {
            _unit = unit;
        }

        public async Task<Response<WishListProductsDto>> Handle(GetWishListProductsPaginatedByUserIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _unit.WishListService
                .GetWishListWithPaginatedItems(request);

            return Success(result);
        }
    }
}
