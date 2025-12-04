using Bustan.Application.Features.Contacts.Commands.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Contacts.Commands.Validators
{
    internal class SendContactMessageValidator : AbstractValidator<SendContactMessageCommand>
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        public SendContactMessageValidator(IStringLocalizer<SharedResources> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.Name]])
                .MaximumLength(50).WithMessage(_stringLocalizer[SharedResourceKeys.UserNameInValid]);

            RuleFor(s => s.PhoneNumber)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.PhoneNumber]])
                .MaximumLength(13).WithMessage(_stringLocalizer[SharedResourceKeys.PhoneNumberInValid]);

            RuleFor(s => s.Address)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.Address]])
                .MaximumLength(150).WithMessage(_stringLocalizer[SharedResourceKeys.AddressInValid]);

            RuleFor(s => s.Message)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.Message]])
                .MaximumLength(300).WithMessage(_stringLocalizer[SharedResourceKeys.MessageInValid]);
        }
    }
}
