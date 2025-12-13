using Bustan.Application.Common.Bases;
using Bustan.Application.Features.CartItems.Queries.Models;
using Bustan.Application.Features.Products.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.CartItems.Queries.Handlers
{
    public class CartItemQueryHandler : ResponseHandler,
        IRequestHandler<CheckProductInCartItemQuery, Response<bool>>,
        IRequestHandler<GetProductDetailsCartQuery, Response<UserProductDetailsDto>>
    {
        private readonly ICartItemService _cartItemService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public CartItemQueryHandler(
            ICartItemService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _cartItemService = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<bool>> Handle(
            CheckProductInCartItemQuery request, CancellationToken cancellationToken)
        {
            var ifExist = await _cartItemService
                .CheckProductInCartItem(request.ProductId);

            if(ifExist)
                return Success(ifExist, 
                    _stringLocalizer[SharedResourceKeys.CartItemExist]);

            return Success(ifExist, 
                _stringLocalizer[SharedResourceKeys.CartItemNotExist]);
        }

        public async Task<Response<UserProductDetailsDto>> Handle(
            GetProductDetailsCartQuery request, CancellationToken cancellationToken)
        {
            var itemDetails = await _cartItemService
                .GetProductDetailsInCartAsync(request.CartId);

            return Success(itemDetails,
                _stringLocalizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
