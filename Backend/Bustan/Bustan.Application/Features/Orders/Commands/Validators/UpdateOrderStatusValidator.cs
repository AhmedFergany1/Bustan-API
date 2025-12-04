using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Orders.Commands.Validators
{
    public class UpdateOrderStatusValidator : AbstractValidator<UpdateOrderStatusCommand>
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public UpdateOrderStatusValidator(
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(x => x.NewStatus)
            .IsInEnum()
            .WithMessage(_stringLocalizer[SharedResourceKeys.InvalidOrderStatus]);
        }
    }
}
