using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Carts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Carts.Commands.Handlers
{
    public class CartCommandHandler : ResponseHandler,
        IRequestHandler<ClearCartByUserId, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public CartCommandHandler(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(ClearCartByUserId request, CancellationToken cancellationToken)
        {
            await _unit.CartService.ClearCartByUserId(request.UserId);

            return Success(request.UserId, _stringLocalizer[SharedResourceKeys.CartCleared]);
        }
    }
}
