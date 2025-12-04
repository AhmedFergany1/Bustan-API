using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Carts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Carts.Commands.Handlers
{
    public class CartCommandHandler : ResponseHandler,
        IRequestHandler<ClearCartByUserId, Response<string>>
    {
        private readonly ICartService _cartService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public CartCommandHandler(
            ICartService cartService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _cartService = cartService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(ClearCartByUserId request, CancellationToken cancellationToken)
        {
            await _cartService.ClearCartByUserId();

            return Success("",
                _stringLocalizer[SharedResourceKeys.CartCleared]);
        }
    }
}
