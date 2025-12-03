using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Categories.Commands.Validators
{
    public class AddCategoryValidator : AbstractValidator<AddCategoryCommand>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        private readonly string[] _allowedExtensions =
           [".jpg", ".jpeg", ".png", ".gif", ".webp" ];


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
            RuleFor(c => c.Name)
                 .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                 .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required]);
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(c => c.Name)
                .MustAsync(async (name, _) => !await _unit.CategoryService.IsNameExistAsync(name))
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
