using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.WishListProducts.Commands.Validators
{
    public class AddWishListProductValidator : AbstractValidator<AddWishListProductCommand>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public AddWishListProductValidator(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> localizer)
        {
            _unit = unit;
            _localizer = localizer;
            ApplyCustomValidationRules();
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(wp => wp.ProductId)
                .MustAsync(async (productId, cancellation) =>
                {
                    return await _unit.WishListProductService.IsExistAsync(productId);
                }).WithMessage(_localizer[SharedResourceKeys.ProductNotFound]);
        }
    }
}
