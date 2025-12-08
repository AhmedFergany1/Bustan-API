using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Authentication.Commands.Validators
{
    public class ResendConfirmationRequestValidator
        : AbstractValidator<ResendConfirmationRequestCommand>
    {
        public ResendConfirmationRequestValidator(
            IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(c => c.Email)
                .NotEmpty().WithMessage(localizer[
                    SharedResourceKeys.EmailRequired])
                .EmailAddress().WithMessage(localizer[
                    SharedResourceKeys.EmailInValid])
                .MaximumLength(100).WithMessage(localizer[
                    SharedResourceKeys.EmailInValid]);
        }
    }
}
