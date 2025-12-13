using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishListProducts.Commands.Validators
{
    public class AddWishListProductValidator : AbstractValidator<AddWishListProductCommand>
    {
        private readonly IProductService _ProductService;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public AddWishListProductValidator(
            IProductService ProductService,
            IStringLocalizer<SharedResources> localizer)
        {
            _ProductService = ProductService;
            _localizer = localizer;
            ApplyCustomValidationRules();
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(wp => wp.ProductId)
                .MustAsync(async (productId, cancellation) =>
                {
                    return await _ProductService.IsExistAsync(productId);
                }).WithMessage(_localizer[SharedResourceKeys.ProductNotFound]);
        }
    }
}
