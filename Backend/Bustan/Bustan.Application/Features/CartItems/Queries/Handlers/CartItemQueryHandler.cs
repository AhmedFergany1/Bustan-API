using Bustan.Application.Common.Bases;
using Bustan.Application.Features.CartItems.Queries.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.CartItems.Queries.Handlers
{
    public class CartItemQueryHandler : ResponseHandler,
        IRequestHandler<CheckProductInCartItemQuery, Response<bool>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public CartItemQueryHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<bool>> Handle(CheckProductInCartItemQuery request, CancellationToken cancellationToken)
        {
            var ifExist = await _unit.CartItemService.CheckProductInCartItem(request);

            if(ifExist)
                return Success(ifExist, _stringLocalizer[SharedResourceKeys.CartItemExist]);

            return Success(ifExist, _stringLocalizer[SharedResourceKeys.CartItemNotExist]);
        }
    }
}
