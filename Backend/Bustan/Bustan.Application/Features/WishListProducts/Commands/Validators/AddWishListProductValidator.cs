using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishListProducts.Commands.Validators
{
    public class AddWishListProductValidator : AbstractValidator<AddWishListProductCommand>
    {
        private readonly IWishListProductService _wishListProductService;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public AddWishListProductValidator(
            IWishListProductService wishListProductService,
            IStringLocalizer<SharedResources> localizer)
        {
            _wishListProductService = wishListProductService;
            _localizer = localizer;
            ApplyCustomValidationRules();
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(wp => wp.ProductId)
                .MustAsync(async (productId, cancellation) =>
                {
                    return await _wishListProductService.IsExistAsync(productId);
                }).WithMessage(_localizer[SharedResourceKeys.ProductNotFound]);
        }
    }
}
