using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Categories.Commands.Validators
{
    public class UpdateCategoryValidator : AbstractValidator<UpdateCategoryCommand>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        private readonly string[] _allowedExtensions =
          [".jpg", ".jpeg", ".png", ".gif", ".webp"];
        public UpdateCategoryValidator(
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
                .MustAsync(async (model, name, _) => !await _unit.CategoryService.IsNameExistAsync(name, model.Id))
                .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryExist]);
            
            RuleFor(c => c.File)
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                .Must(file => file.Length > 0)
                    .WithMessage(_stringLocalizer[SharedResourceKeys.Empty])
                .Must(BeAValidImage)
                    .WithMessage(_stringLocalizer[SharedResourceKeys.ImageValid]);
        }

        private bool BeAValidImage(IFormFile file)
        {
            if (file == null) return false;

            var extension = Path.GetExtension(file.FileName).ToLower();

            return _allowedExtensions.Contains(extension);
        }
    }
}
