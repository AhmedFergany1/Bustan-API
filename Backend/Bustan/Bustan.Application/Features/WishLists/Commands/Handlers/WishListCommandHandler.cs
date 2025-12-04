using Bustan.Application.Common.Bases;
using Bustan.Application.Features.WishLists.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishLists.Commands.Handlers
{
    public class WishListCommandHandler : ResponseHandler,
        IRequestHandler<ClearWishListByUserIdCommand, Response<string>>
    {
        private readonly IWishListService _wishListService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public WishListCommandHandler(
            IWishListService wishListService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _wishListService = wishListService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(ClearWishListByUserIdCommand request, CancellationToken cancellationToken)
        {
            await _wishListService.ClearWishListByUserId();

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.WishListCleared]);
        }
    }
}
