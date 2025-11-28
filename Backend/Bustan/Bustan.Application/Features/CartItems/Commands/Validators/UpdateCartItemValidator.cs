using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.CartItems.Commands.Validators
{
    public class UpdateCartItemValidator : AbstractValidator<UpdateCartItemCommand>
    {
        public UpdateCartItemValidator()
        {
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(ci => ci.Quantity)
                .GreaterThanOrEqualTo(0).WithMessage("Quantity must greater than 0");

            RuleFor(ci => ci.UnitPrice)
                .NotEmpty().WithMessage("UnitPrice is required")
                .GreaterThanOrEqualTo(0).WithMessage("UnitPrice must positive");
        }
    }
}
