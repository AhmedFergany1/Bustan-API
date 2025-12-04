using Bustan.Application.Features.Suppliers.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Suppliers.Commands.Validators
{
    public class UpdateSupplierValidator : AbstractValidator<UpdateSupplierCommand>
    {
        private readonly ISupplierService _supplierService;
        private readonly IStringLocalizer<SharedResources> _localizer;


        public UpdateSupplierValidator(
            ISupplierService supplierService,
            IStringLocalizer<SharedResources> localizer)
        {
            _supplierService = supplierService;
            _localizer = localizer;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }


        public void ApplyValidationRules()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.Name]])
                .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.Name]]);

            RuleFor(p => p.PhoneNumber)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.PhoneNumber]])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.PhoneNumber]])
                 .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage(_localizer[SharedResourceKeys.PhoneNumberInValid]);

            RuleFor(p => p.Address)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.Address]])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.Address]])
                 .MaximumLength(150).WithMessage(_localizer[SharedResourceKeys.AddressInValid]);

            RuleFor(p => p.Email)
                .EmailAddress().WithMessage(_localizer[SharedResourceKeys.EmailInValid])
                .When(p => !string.IsNullOrWhiteSpace(p.Email));
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (model, name, _) => !await _supplierService.IsNameExistAsync(name, model.Id))
                .WithMessage(_localizer[SharedResourceKeys.SupplierNameExist]);
        }
    }
}
