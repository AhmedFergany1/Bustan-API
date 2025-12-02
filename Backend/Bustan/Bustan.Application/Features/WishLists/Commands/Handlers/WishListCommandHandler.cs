using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishLists.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishLists.Commands.Handlers
{
    public class WishListCommandHandler : ResponseHandler,
        IRequestHandler<ClearWishListByUserIdCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public WishListCommandHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(ClearWishListByUserIdCommand request, CancellationToken cancellationToken)
        {
            await _unit.WishListService.ClearWishListByUserId(request.AppUserId);

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.WishListCleared]);
        }
    }
}
