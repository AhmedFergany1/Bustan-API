using Bustan.Application.Features.Contacts.Commands.Models;
using FluentValidation;

namespace Bustan.Application.Features.Contacts.Commands.Validators
{
    internal class SendContactMessageValidator : AbstractValidator<SendContactMessageCommand>
    {
        public SendContactMessageValidator()
        {
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("Name is required")
                .MaximumLength(50).WithMessage("Name must less than 50 charachter");

            RuleFor(s => s.PhoneNumber)
                .NotEmpty().WithMessage("PhoneNumber is required")
                .MaximumLength(13).WithMessage("PhoneNumber must less than 13 number");

            RuleFor(s => s.Address)
                .NotEmpty().WithMessage("Address is required")
                .MaximumLength(150).WithMessage("Address must less than 150 charachter");

            RuleFor(s => s.Message)
                .NotEmpty().WithMessage("Message is required")
                .MaximumLength(300).WithMessage("Message must less than 300 charachter");
        }
    }
}
