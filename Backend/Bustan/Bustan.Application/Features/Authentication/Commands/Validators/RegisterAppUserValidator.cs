using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Authentication.Commands.Validators
{
    public class RegisterAppUserValidator : AbstractValidator<RegisterAppUserCommand>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public RegisterAppUserValidator(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(c => c.FName)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.FNameRequired])
                .MaximumLength(50).WithMessage(_stringLocalizer[SharedResourceKeys.FNameInValid]);

            RuleFor(c => c.LName)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.LNameRequired])
                 .MaximumLength(50).WithMessage(_stringLocalizer[SharedResourceKeys.LNameInValid]);

            RuleFor(c => c.UserName)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.UserNameRequired])
                .MaximumLength(50).WithMessage(_stringLocalizer[SharedResourceKeys.UserNameInValid]);

            RuleFor(c => c.City)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.CityRequired])
                .MaximumLength(100).WithMessage(_stringLocalizer[SharedResourceKeys.CityInValid]);

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.EmailRequired])
                .EmailAddress().WithMessage(_stringLocalizer[SharedResourceKeys.EmailInValid])
                .MaximumLength(100).WithMessage(_stringLocalizer[SharedResourceKeys.EmailInValid]);

            RuleFor(c => c.Password)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.PasswordRequired])
                .MinimumLength(6).WithMessage(_stringLocalizer[SharedResourceKeys.PasswordInValid])
                .MaximumLength(100).WithMessage(_stringLocalizer[SharedResourceKeys.PasswordInValid]);
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(c => c.UserName)
                .MustAsync(async (userName, cancellation) =>
                {
                    return !await _unit.AppUserService.IsNameExistAsync(userName);
                })
                .WithMessage(_stringLocalizer[SharedResourceKeys.UserNameAlreadyExists]);

            RuleFor(c => c.Email)
                .MustAsync(async (email, cancellation) =>
                {
                    return !await _unit.AppUserService.IsEmailExistAsync(email);
                })
                .WithMessage(_stringLocalizer[SharedResourceKeys.EmailAlreadyExists]);

            RuleFor(c => c.Password)
                .Must(password =>
                {
                    // Example: Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character
                    bool hasUpper = false, hasLower = false, hasDigit = false, hasSpecial = false;
                    foreach (var ch in password)
                    {
                        if (char.IsUpper(ch)) hasUpper = true;
                        else if (char.IsLower(ch)) hasLower = true;
                        else if (char.IsDigit(ch)) hasDigit = true;
                        else if (!char.IsLetterOrDigit(ch)) hasSpecial = true;
                    }
                    return hasUpper && hasLower && hasDigit && hasSpecial;
                })
                .WithMessage(_stringLocalizer[SharedResourceKeys.PasswordNotMatch]);

            RuleFor(c => c.Password)
                .Must(password =>
                {
                    // Example: Password must not contain whitespace
                    return !password.Any(char.IsWhiteSpace);
                })
                .WithMessage(_stringLocalizer[SharedResourceKeys.PasswordSpace]);
        }
    }
}

