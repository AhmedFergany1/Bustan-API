using Bustan.Application.Features.Authentication.Commands.Models;
using FluentValidation;

namespace Bustan.Application.Features.Authentication.Commands.Validators
{
    public class SignInValidator: AbstractValidator<SignInCommand>
    {
        public SignInValidator()
        {
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.UserNameOrEmail)
                .NotEmpty().WithMessage("UserName or Email is required");

            RuleFor(s => s.Password)
                .NotEmpty().WithMessage("Password is required");
        }
    }
}
