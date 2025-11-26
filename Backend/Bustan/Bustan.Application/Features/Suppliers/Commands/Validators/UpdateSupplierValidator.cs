using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.Suppliers.Commands.Validators
{
    public class UpdateSupplierValidator : AbstractValidator<UpdateSupplierCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public UpdateSupplierValidator(IUnitOfWorkService unit)
        {
            _unit = unit;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.Name)
                 .NotEmpty().WithMessage("Supplier Name is empty!")
                 .NotNull().WithMessage("Supplier Name is required");

            RuleFor(p => p.PhoneNumber)
                 .NotEmpty().WithMessage("Phone Number is empty!")
                 .NotNull().WithMessage("Phone Number is required")
                 .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Phone Number is not valid");

            RuleFor(p => p.Address)
                 .NotEmpty().WithMessage("Address is empty!")
                 .NotNull().WithMessage("Address is required")
                 .MaximumLength(500).WithMessage("Address must not exceed 500 characters");

            RuleFor(p => p.Email)
                .EmailAddress().WithMessage("Email is not valid")
                .When(p => !string.IsNullOrWhiteSpace(p.Email));
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (model, name, _) => !await _unit.SupplierService.IsNameExistAsync(name, model.Id))
                .WithMessage("Supplier Name already exists!");
        }
    }
}
