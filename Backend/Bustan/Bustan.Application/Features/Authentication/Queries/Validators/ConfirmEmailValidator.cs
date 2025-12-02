using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Features.Authentication.Queries.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.Authentication.Queries.Validators
{
    public class ConfirmEmailValidator : AbstractValidator<ConfirmEmailQuery>
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        public ConfirmEmailValidator(IStringLocalizer<SharedResources> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.UserId)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.UserIdRequired]);

            RuleFor(s => s.Code)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.CodeRequired]);
        }
    }
}
