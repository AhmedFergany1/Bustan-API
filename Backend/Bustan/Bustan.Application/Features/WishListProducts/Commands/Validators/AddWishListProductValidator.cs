using Bustan.Application.Features.WishListProducts.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.WishListProducts.Commands.Validators
{
    public class AddWishListProductValidator : AbstractValidator<AddWishListProductCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public AddWishListProductValidator(IUnitOfWorkService unit)
        {
            _unit = unit;
            ApplyCustomValidationRules();
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(wp => wp.ProductId)
                .MustAsync(async (productId, cancellation) =>
                {
                    return await _unit.WishListProductService.IsExistAsync(productId);
                }).WithMessage("ProductId not Found");
        }
    }
}
