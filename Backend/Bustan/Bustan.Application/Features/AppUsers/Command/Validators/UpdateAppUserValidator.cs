using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.AppUsers.Command.Validators
{
    public class UpdateAppUserValidator : AbstractValidator<UpdateAppUserCommand>
    {
        private readonly IAppUserService _appUserService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public UpdateAppUserValidator(
            IAppUserService appUserService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _appUserService = appUserService;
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
        }
        public void ApplyCustomValidationRules()
        {
            //RuleFor(c => c.UserName)
            //    .MustAsync(async (model, userName, cancellation) =>
            //    {
            //        return !await _appUserService.IsNameExistAsync(userName, model.Id);
            //    })
            //    .WithMessage(_stringLocalizer[SharedResourceKeys.UserNameAlreadyExists]);
        }
    }
}
