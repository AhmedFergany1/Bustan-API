using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Categories.Commands.Validators
{
    public class AddCategoryValidator : AbstractValidator<AddCategoryCommand>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public AddCategoryValidator(
            IUnitOfWorkService unit,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _unit = unit;
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.Name)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                 .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required]);
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (name, _) => !await _unit.CategoryService.IsNameExistAsync(name))
                .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryExist]);
        }
    }
}
