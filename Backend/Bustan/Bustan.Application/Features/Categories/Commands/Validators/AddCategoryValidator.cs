using Bustan.Application.Features.Categories.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using FluentValidation;

namespace Bustan.Application.Features.Categories.Commands.Validators
{
    public class AddCategoryValidator : AbstractValidator<AddCategoryCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public AddCategoryValidator(IUnitOfWorkService unit)
        {
            _unit = unit;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.Name)
                 .NotEmpty().WithMessage("Category Name is empty!")
                 .NotNull().WithMessage("Category Name is required");
        }

        public void ApplyCustomValidationRules()
        {
            RuleFor(p => p.Name)
                .MustAsync(async (name, _) => !await _unit.CategoryService.IsNameExistAsync(name))
                .WithMessage("Category Name already exists!");
        }
    }
}
