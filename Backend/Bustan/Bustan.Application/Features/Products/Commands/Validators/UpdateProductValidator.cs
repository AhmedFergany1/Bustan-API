using Bustan.Application.Features.Products.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.Products.Commands.Validators
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public UpdateProductValidator(IUnitOfWorkService unit) 
        {
            _unit = unit;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(p => p.Name)
                 .NotEmpty().WithMessage("Product Name is empty!")
                 .NotNull().WithMessage("Product Name is required");

            RuleFor(p => p.ShortDescription)
                 .NotEmpty().WithMessage("Short Description is empty!")
                 .NotNull().WithMessage("Short Description is required");

            RuleFor(p => p.Description)
                 .NotEmpty().WithMessage("Description is empty!")
                 .NotNull().WithMessage("Description is required");

            RuleFor(p => p.PurchasePrice)
                 .NotEmpty().WithMessage("Purchase Price is empty!")
                 .NotNull().WithMessage("Purchase Price is required")
                 .GreaterThan(-1).WithMessage("Purchase Price must be positive");

            RuleFor(p => p.SellingPrice)
                .NotEmpty().WithMessage("Selling Price is empty!")
                .NotNull().WithMessage("Selling Price is required")
                .GreaterThan(-1).WithMessage("Selling Price must be positive");

            RuleFor(p => p.InStock)
                .NotEmpty().WithMessage("InStock is empty!")
                .NotNull().WithMessage("InStock is required")
                .GreaterThan(-1).WithMessage("InStock must be positive");

            RuleFor(p => p.SoldQuantity)
                .GreaterThan(-1).WithMessage("Sold Quantity must be positive");

            RuleFor(p => p.CategoryId)
                .NotEmpty().WithMessage("CategoryId is empty!")
                .NotNull().WithMessage("CategoryId is required");

            RuleFor(p => p.SupplierId)
                .NotEmpty().WithMessage("SupplierId is empty!")
                .NotNull().WithMessage("SupplierId is required");
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (model, name, _) => !await _unit.ProductService.IsNameExistAsync(name, model.Id))
                .WithMessage("Product Name is exist already");

            RuleFor(p => p.CategoryId)
               .MustAsync(async (id, _) => await _unit.CategoryService.IsExistAsync(id))
               .WithMessage("CategoryId is not exist");

            RuleFor(p => p.SupplierId)
               .MustAsync(async (id, _) => await _unit.SupplierService.IsExistAsync(id))
               .WithMessage("SupplierId is not exist");
        }
    }
}
