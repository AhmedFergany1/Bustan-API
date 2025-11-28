using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Carts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Carts.Commands.Handlers
{
    public class CartCommandHandler : ResponseHandler,
        IRequestHandler<ClearCartByUserId, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public CartCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(ClearCartByUserId request, CancellationToken cancellationToken)
        {
            await _unit.CartService.ClearCartByUserId(request.UserId);

            return Success(request.UserId, "Cart of this user id cleared successfully");
        }
    }
}
