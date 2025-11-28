using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.CartItems.Commands.Validators
{
    public class AddCartItemValidator : AbstractValidator<AddCartItemCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public AddCartItemValidator(IUnitOfWorkService unit)
        {
            _unit = unit;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(ci => ci.Quantity)
                .NotEmpty().WithMessage("Quantity is required")
                .GreaterThanOrEqualTo(1).WithMessage("Quantity must greater than 0");

            RuleFor(ci => ci.UnitPrice)
                .NotEmpty().WithMessage("UnitPrice is required")
                .GreaterThanOrEqualTo(0).WithMessage("UnitPrice must positive");
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(ci => ci.CartId)
                .MustAsync(async (cartId, cancellation) =>
                {
                    return await _unit.CartService.IsExistAsync(cartId);
                }).WithMessage("CartId not Found");

            RuleFor(ci => ci.ProductId)
                .MustAsync(async (productId, cancellation) =>
                {
                    return await _unit.ProductService.IsExistAsync(productId);
                }).WithMessage("ProductId not Found");
        }
    }
}
