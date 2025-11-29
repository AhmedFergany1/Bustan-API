using Bustan.Application.Common.Bases;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.CartItems.Commands.Handlers
{
    public class CartItemCommandHandler : ResponseHandler,
        IRequestHandler<AddCartItemCommand, Response<string>>,
        IRequestHandler<UpdateCartItemCommand, Response<string>>,
        IRequestHandler<DeleteCartItemCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public CartItemCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
        {
            var cartId = await _unit.CartItemService.AddCartItemAsync(request);

            return Success(cartId, "CartItem added Successfully");
        }

        public async Task<Response<string>> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            await _unit.CartItemService.UpdateCartItemAsync(request);

            return Success(request.ItemId, "CartItem updated Successfully");
        }

        public async Task<Response<string>> Handle(DeleteCartItemCommand request, CancellationToken cancellationToken)
        {
            await _unit.CartItemService.DeleteCartItemAsync(request.AppUserId, request.ItemId);

            return Deleted<string>("CartItem deleted Successfully");
        }
    }
}
