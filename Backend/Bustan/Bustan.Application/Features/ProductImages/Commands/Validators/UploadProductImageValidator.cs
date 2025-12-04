using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Features.ProductImages.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.ProductImages.Commands.Validators
{
    public class UploadProductImageValidator : AbstractValidator<UploadProductImageCommand>
    {
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        private readonly string[] _allowedExtensions =
           [".jpg", ".jpeg", ".png", ".gif", ".webp"];


        public UploadProductImageValidator(IStringLocalizer<SharedResources> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ApplyCustomValidationRules();
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(c => c.File)
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required, _stringLocalizer[SharedResourceKeys.Image]])
                .Must(file => file.Length > 0)
                    .WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.Image]])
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
