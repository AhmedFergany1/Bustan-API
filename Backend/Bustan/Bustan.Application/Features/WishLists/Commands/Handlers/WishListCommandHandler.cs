using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishLists.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using MediatR;

namespace Bustan.Application.Features.WishLists.Commands.Handlers
{
    public class WishListCommandHandler : ResponseHandler,
        IRequestHandler<ClearWishListByUserIdCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;

        public WishListCommandHandler(IUnitOfWorkService unit)
        {
            _unit = unit;
        }
        public async Task<Response<string>> Handle(ClearWishListByUserIdCommand request, CancellationToken cancellationToken)
        {
            await _unit.WishListService.ClearWishListByUserId(request.AppUserId);

            return Deleted<string>("WishList products cleared successfully");
        }
    }
}
