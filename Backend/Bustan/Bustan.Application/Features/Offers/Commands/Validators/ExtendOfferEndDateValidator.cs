using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Offers.Commands.Validators
{
    public class ExtendOfferEndDateValidator : AbstractValidator<ExtendOfferEndDateCommand>
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public ExtendOfferEndDateValidator(IStringLocalizer<SharedResources> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ApplyCustomValidationRules();
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(x => x.NewEndDate)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.EndDateRequired])
                .GreaterThan(DateTime.UtcNow)
                .WithMessage(_stringLocalizer[SharedResourceKeys.EndDateMustBeFuture]);
        }
    }
}
