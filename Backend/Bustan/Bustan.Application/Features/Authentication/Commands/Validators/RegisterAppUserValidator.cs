using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.Authentication.Commands.Validators
{
    public class RegisterAppUserValidator : AbstractValidator<RegisterAppUserCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public RegisterAppUserValidator(IUnitOfWorkService unit)
        {
            _unit = unit;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(c => c.FName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(50).WithMessage("First name must not exceed 50 characters.");

            RuleFor(c => c.LName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(50).WithMessage("Last name must not exceed 50 characters.");

            RuleFor(c => c.UserName)
                .NotEmpty().WithMessage("Username is required.")
                .MaximumLength(50).WithMessage("Username must not exceed 50 characters.");

            RuleFor(c => c.City)
                .NotEmpty().WithMessage("City is required.")
                .MaximumLength(100).WithMessage("City must not exceed 100 characters.");

            RuleFor(c => c.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email is required.")
                .MaximumLength(100).WithMessage("Email must not exceed 100 characters.");

            RuleFor(c => c.Password)
                .NotEmpty().WithMessage("Password is required.")
                .MinimumLength(6).WithMessage("Password must be at least 6 characters long.")
                .MaximumLength(100).WithMessage("Password must not exceed 100 characters.");
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(c => c.UserName)
                .MustAsync(async (userName, cancellation) =>
                {
                    return !await _unit.AppUserService.IsNameExistAsync(userName);
                })
                .WithMessage("Username already exists.");

            RuleFor(c => c.Email)
                .MustAsync(async (email, cancellation) =>
                {
                    return !await _unit.AppUserService.IsEmailExistAsync(email);
                })
                .WithMessage("Email already exists.");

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
                .WithMessage("Password must contain at least one uppercase letter, one lowercase letter, one digit, and one special character.");

            RuleFor(c => c.Password)
                .Must(password =>
                {
                    // Example: Password must not contain whitespace
                    return !password.Any(char.IsWhiteSpace);
                })
                .WithMessage("Password must not contain whitespace.");
        }
    }
}
