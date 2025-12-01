using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Features.Authentication.Queries.Models;
using FluentValidation;


namespace Bustan.Application.Features.Authentication.Queries.Validators
{
    public class ConfirmEmailValidator : AbstractValidator<ConfirmEmailQuery>
    {
        public ConfirmEmailValidator()
        {
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.UserId)
                .NotEmpty().WithMessage("UserId is required");

            RuleFor(s => s.Code)
                .NotEmpty().WithMessage("Code is required");
        }
    }
}
