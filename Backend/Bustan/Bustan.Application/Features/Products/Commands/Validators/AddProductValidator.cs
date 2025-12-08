using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Products.Commands.Validators
{
    public class AddProductValidator : AbstractValidator<AddProductCommand>
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISupplierService _supplierService;
        private readonly IStringLocalizer<SharedResources> _localizer;

        public AddProductValidator(
            IProductService productService,
            ICategoryService categoryService,
            ISupplierService supplierService,
            IStringLocalizer<SharedResources> localizer)
        {
            _productService = productService;
            _categoryService = categoryService;
            _supplierService = supplierService;
            _localizer = localizer;

            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(p => p.Name)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.ProductName]])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.ProductName]]);

            RuleFor(p => p.ShortDescription)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.ShortDescription]])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.ShortDescription]]);

            RuleFor(p => p.Description)
                 .MaximumLength(500).WithMessage(_localizer[SharedResourceKeys.DescriptionLength]);

            //RuleFor(p => p.Description)
            //     .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.Description]])
            //     .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.Description]]);

            RuleFor(p => p.PurchasePrice)
                 .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.PurchasePrice]])
                 .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.PurchasePrice]])
                 .GreaterThan(-1).WithMessage(_localizer[SharedResourceKeys.MustBePositive, _localizer[SharedResourceKeys.PurchasePrice]]);

            RuleFor(p => p.SellingPrice)
                .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.SellingPrice]])
                .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.SellingPrice]])
                .GreaterThan(-1).WithMessage(_localizer[SharedResourceKeys.MustBePositive, _localizer[SharedResourceKeys.SellingPrice]]);

            RuleFor(p => p.InStock)
                .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.InStock]])
                .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.InStock]])
                .GreaterThan(-1).WithMessage(_localizer[SharedResourceKeys.MustBePositive, _localizer[SharedResourceKeys.InStock]]);

            RuleFor(p => p.SoldQuantity)
                .GreaterThan(-1).WithMessage(_localizer[SharedResourceKeys.MustBePositive, _localizer[SharedResourceKeys.SoldQuantity]]);

            RuleFor(p => p.CategoryId)
                .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.CategoryId]])
                .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.CategoryId]]);

            RuleFor(p => p.SupplierId)
                .NotEmpty().WithMessage(_localizer[SharedResourceKeys.Empty, _localizer[SharedResourceKeys.SupplierId]])
                .NotNull().WithMessage(_localizer[SharedResourceKeys.Required, _localizer[SharedResourceKeys.SupplierId]]);
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (name, _) => !await _productService.IsNameExistAsync(name))
                .WithMessage(_localizer[SharedResourceKeys.AlreadyExists, _localizer[SharedResourceKeys.ProductName]]);

            RuleFor(p => p.CategoryId)
               .MustAsync(async (id, _) => await _categoryService.IsExistAsync(id))
               .WithMessage(_localizer[SharedResourceKeys.NotExist, _localizer[SharedResourceKeys.CategoryId]]);

            RuleFor(p => p.SupplierId)
               .MustAsync(async (id, _) => await _supplierService.IsExistAsync(id))
               .WithMessage(_localizer[SharedResourceKeys.NotExist, _localizer[SharedResourceKeys.SupplierId]]);
        }
    }

}
