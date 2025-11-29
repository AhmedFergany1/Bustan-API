using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.Offers.Commands.Validators
{
    public class ExtendOfferEndDateValidator : AbstractValidator<ExtendOfferEndDateCommand>
    {
        public ExtendOfferEndDateValidator()
        {
            ApplyCustomValidationRules();
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(x => x.NewEndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(DateTime.UtcNow)
                .WithMessage("New end date must be in the future.");
        }
    }
}
