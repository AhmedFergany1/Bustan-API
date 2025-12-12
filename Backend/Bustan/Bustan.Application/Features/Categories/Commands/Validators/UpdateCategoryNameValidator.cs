using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Categories.Commands.Validators
{
    public class UpdateCategoryNameValidator 
        : AbstractValidator<UpdateCategoryNameCommand>
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public UpdateCategoryNameValidator(
            ICategoryService categoryService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _categoryService = categoryService;
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.CategoryName)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.CategoryName]])
                 .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required, _stringLocalizer[SharedResourceKeys.CategoryName]]);
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.CategoryName)
                .MustAsync(async (model, name, _) => !await _categoryService.IsNameExistAsync(name, model.CategoryId))
                .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryExist]);
        }
    }
}
