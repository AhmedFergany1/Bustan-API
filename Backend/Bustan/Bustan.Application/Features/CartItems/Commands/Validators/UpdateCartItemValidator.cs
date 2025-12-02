using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.CartItems.Commands.Validators
{
    public class UpdateCartItemValidator : AbstractValidator<UpdateCartItemCommand>
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public UpdateCartItemValidator(IStringLocalizer<SharedResources> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(ci => ci.Quantity)
                .GreaterThanOrEqualTo(0).WithMessage(_stringLocalizer[SharedResourceKeys.QuantityInValid]);
        }
    }
}
