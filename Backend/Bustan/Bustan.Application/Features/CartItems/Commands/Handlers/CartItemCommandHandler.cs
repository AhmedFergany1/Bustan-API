using Bustan.Application.Common.Bases;
using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.CartItems.Commands.Handlers
{
    public class CartItemCommandHandler : ResponseHandler,
        IRequestHandler<AddCartItemCommand, Response<string>>,
        IRequestHandler<UpdateCartItemCommand, Response<string>>,
        IRequestHandler<DeleteCartItemCommand, Response<string>>
    {
        private readonly ICartItemService _cartItemService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public CartItemCommandHandler(
            ICartItemService cartItemService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _cartItemService = cartItemService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(
            AddCartItemCommand request, CancellationToken cancellationToken)
        {
            var cartId = await _cartItemService.AddCartItemAsync(request);

            return Success(cartId, _stringLocalizer[SharedResourceKeys.CartItemAdded]);
        }

        public async Task<Response<string>> Handle(
            UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            await _cartItemService.UpdateCartItemAsync(request);

            return Success(request.ItemId, 
                _stringLocalizer[SharedResourceKeys.CartItemUpdated]);
        }

        public async Task<Response<string>> Handle(
            DeleteCartItemCommand request, CancellationToken cancellationToken)
        {
            await _cartItemService.DeleteCartItemAsync(request.ItemId);

            return Deleted<string>(
                _stringLocalizer[SharedResourceKeys.CartItemDeleted]);
        }
    }
}
