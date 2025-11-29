using Bustan.Application.Common.Bases;
using Bustan.Application.Features.CartItems.Queries.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;


namespace Bustan.Application.Features.CartItems.Queries.Handlers
{
    public class CartItemQueryHandler : ResponseHandler,
        IRequestHandler<CheckProductInCartItemQuery, Response<bool>>
    {
        private readonly IUnitOfWorkService _unit;

        public CartItemQueryHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<bool>> Handle(CheckProductInCartItemQuery request, CancellationToken cancellationToken)
        {
            var ifExist = await _unit.CartItemService.CheckProductInCartItem(request);

            return Success(ifExist);
        }
    }
}
