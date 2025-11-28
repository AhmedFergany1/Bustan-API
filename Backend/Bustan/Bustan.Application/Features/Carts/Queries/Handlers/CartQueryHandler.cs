using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Features.Carts.Queries.Results;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.Carts.Queries.Handlers
{
    public class CartQueryHandler : ResponseHandler,
        IRequestHandler<GetCartItemsPaginatedByUserId, Response<CartDto>>
    {
        private readonly IUnitOfWorkService _unit;

        public CartQueryHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<CartDto>> Handle(GetCartItemsPaginatedByUserId request, CancellationToken cancellationToken)
        {
           var result = await _unit.CartService.GetCartWithPaginatedItems(request);

            return Success(result);
        }
    }
}
