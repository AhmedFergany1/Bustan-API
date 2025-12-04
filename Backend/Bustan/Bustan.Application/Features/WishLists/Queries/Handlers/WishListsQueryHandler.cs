using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishLists.Queries.Models;
using Bustan.Application.Features.WishLists.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using MediatR;

namespace Bustan.Application.Features.WishLists.Queries.Handlers
{
    public class WishListsQueryHandler : ResponseHandler,
        IRequestHandler<GetWishListProductsPaginatedByUserIdQuery, Response<WishListProductsDto>>
    {
        private readonly IWishListService _wishListService;

        public WishListsQueryHandler(IWishListService wishListService) 
        {
            _wishListService = wishListService;
        }

        public async Task<Response<WishListProductsDto>> Handle(GetWishListProductsPaginatedByUserIdQuery request, CancellationToken cancellationToken)
        {
            var result = await _wishListService
                .GetWishListWithPaginatedItems(request);

            return Success(result);
        }
    }
}
