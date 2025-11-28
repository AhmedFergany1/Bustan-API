using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.AppUsers.Command.Validators
{
    public class UpdateAppUserValidator : AbstractValidator<UpdateAppUserCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public UpdateAppUserValidator(IUnitOfWorkService unit)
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
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(c => c.UserName)
                .MustAsync(async (userName, cancellation) =>
                {
                    return !await _unit.AppUserService.IsNameExistAsync(userName);
                })
                .WithMessage("Username already exists.");
        }
    }
}
