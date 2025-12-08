using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Features.Carts.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Carts.Queries.Handlers
{
    public class CartQueryHandler : ResponseHandler,
        IRequestHandler<GetCartItemsPaginatedByUserId, Response<CartDto>>
    {
        private readonly ICartService _cartService;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public CartQueryHandler(
            ICartService cartService,
            IStringLocalizer<SharedResources> localizer)
        {
            _cartService = cartService;
            _localizer = localizer;
        }
        public async Task<Response<CartDto>> Handle(GetCartItemsPaginatedByUserId request, CancellationToken cancellationToken)
        {
           var result = await _cartService.GetCartWithPaginatedItems(request);

            return Success(result, 
                _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
