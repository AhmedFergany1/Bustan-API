using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Suppliers.Commands.Validators
{
    public class UpdateSupplierValidator : AbstractValidator<UpdateSupplierCommand>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public UpdateSupplierValidator(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> localizer)
        {
            _unit = unit;
            _localizer = localizer;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty])
                .NotNull().WithMessage(_localizer[SharedResourceKeys.Required]);

            RuleFor(p => p.PhoneNumber)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required])
                 .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage(_localizer[SharedResourceKeys.PhoneNumberInValid]);

            RuleFor(p => p.Address)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required])
                 .MaximumLength(150).WithMessage(_localizer[SharedResourceKeys.AddressInValid]);

            RuleFor(p => p.Email)
                .EmailAddress().WithMessage(_localizer[SharedResourceKeys.EmailInValid])
                .When(p => !string.IsNullOrWhiteSpace(p.Email));
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (model, name, _) => !await _unit.SupplierService.IsNameExistAsync(name, model.Id))
                .WithMessage(_localizer[SharedResourceKeys.SupplierNameExist]);
        }
    }
}
