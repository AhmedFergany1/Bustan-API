using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Features.Carts.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using MediatR;

namespace Bustan.Application.Features.Carts.Queries.Handlers
{
    public class CartQueryHandler : ResponseHandler,
        IRequestHandler<GetCartItemsPaginatedByUserId, Response<CartDto>>
    {
        private readonly ICartService _cartService;

        public CartQueryHandler(ICartService cartService)
        {
            _cartService = cartService;
        }
        public async Task<Response<CartDto>> Handle(GetCartItemsPaginatedByUserId request, CancellationToken cancellationToken)
        {
           var result = await _cartService.GetCartWithPaginatedItems(request);

            return Success(result);
        }
    }
}
