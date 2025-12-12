using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Products.Commands.Validators
{
    public class UpdateProductNameValidator 
        : AbstractValidator<UpdateProductNameCommand>
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public UpdateProductNameValidator(
            IProductService productService,
            IStringLocalizer<SharedResources> localizer)
        {
            _productService = productService;
            _localizer = localizer;

            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(p => p.ProductName)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.ProductName]])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.ProductName]]);
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.ProductName)
                .MustAsync(async (model, name, _) => !await _productService.IsNameExistAsync(name, model.ProductName))
                .WithMessage(_localizer[SharedResourceKeys.AlreadyExists, _localizer[SharedResourceKeys.ProductName]]);
        }
    }
}
