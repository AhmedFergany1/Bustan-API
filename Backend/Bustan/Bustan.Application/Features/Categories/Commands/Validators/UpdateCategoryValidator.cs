using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Categories.Commands.Validators
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        private readonly string[] _allowedExtensions =
          [".jpg", ".jpeg", ".png", ".gif", ".webp"];
        public UpdateCategoryValidator(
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
            RuleFor(s => s.Name)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.CategoryName]])
                 .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required, _stringLocalizer[SharedResourceKeys.CategoryName]]);
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (model, name, _) => !await _categoryService.IsNameExistAsync(name, model.Id))
                .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryExist]);
            
            RuleFor(c => c.File)
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required, _stringLocalizer[SharedResourceKeys.Image]])
                .Must(file => file.Length > 0)
                    .WithMessage(_stringLocalizer[SharedResourceKeys.Empty])
                .Must(BeAValidImage)
                    .WithMessage(_stringLocalizer[SharedResourceKeys.ImageValid, _stringLocalizer[SharedResourceKeys.Image]]);
        }

        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;

            var extension = Path.GetExtension(file.FileName).ToLower();

            return _allowedExtensions.Contains(extension);
        }
    }
}
