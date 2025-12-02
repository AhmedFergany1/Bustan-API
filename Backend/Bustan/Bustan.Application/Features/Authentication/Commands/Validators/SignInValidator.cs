using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Authentication.Commands.Validators
{
    public class SignInValidator: AbstractValidator<SignInCommand>
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        public SignInValidator(IStringLocalizer<SharedResources> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.UserNameOrEmail)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.UserNameOrEmailRequired]);

            RuleFor(s => s.Password)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.PasswordRequired]);
        }
    }
}
