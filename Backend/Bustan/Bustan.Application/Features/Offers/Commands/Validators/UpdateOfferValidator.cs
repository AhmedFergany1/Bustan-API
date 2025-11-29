using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Enum;
using FluentValidation;

namespace Bustan.Application.Features.Offers.Commands.Validators
{
    public class UpdateOfferValidator : AbstractValidator<UpdateOfferCommand>
    {
        private readonly IUnitOfWorkService _unit;

        public UpdateOfferValidator(IUnitOfWorkService unit)
        {
            _unit = unit;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(s => s.Title)
                .NotEmpty().WithMessage("Title is empty!")
                .NotNull().WithMessage("Title is required")
                .MaximumLength(50).WithMessage("Length must less than 50 charachter");

            RuleFor(s => s.Description)
                .NotEmpty().WithMessage("Description is empty!")
                .NotNull().WithMessage("Description is required")
                .MaximumLength(200).WithMessage("Description must less than 200 charachter");

            RuleFor(s => s.Discount)
                .NotEmpty().WithMessage("Discount is empty!")
                .NotNull().WithMessage("Discount is required")
                .GreaterThan(0).WithMessage("Discount must greater than 0")
                .LessThanOrEqualTo(100).WithMessage("Discount must less than 100");

            RuleFor(o => o.Type)
                .IsInEnum().WithMessage("Invalid offer type. Allowed types: General, Category, OnlyProduct.");

        }
        public void ApplyCustomValidationRules()
        {
            When(o => o.Type == OfferType.Category, () =>
            {
                RuleFor(o => o.CategoryId)
                    .NotEmpty().NotNull()
                    .WithMessage("CategoryId is required when offer type is 'Category'.")
                    .MustAsync(async (id, _) => await _unit.CategoryService.IsExistAsync(id))
                    .WithMessage("CategoryId not Found!");
            });

            When(o => o.Type == OfferType.General, () =>
            {
                RuleFor(o => o.CategoryId)
                    .Empty()
                    .WithMessage("CategoryId must not be sent when offer type is 'General'.");
            });

            When(o => o.Type == OfferType.OnlyProduct, () =>
            {
                RuleFor(o => o.CategoryId)
                    .Empty()
                    .WithMessage("CategoryId must not be sent when offer type is 'OnlyProduct'.");
            });

            RuleFor(o => o.StartDate)
               .NotEmpty().WithMessage("Start date is required.")
               .Must(BeTodayOrFuture).WithMessage("Start date must be today or a future date.");

            RuleFor(o => o.EndDate)
                .NotEmpty().WithMessage("End date is required.")
                .GreaterThan(o => o.StartDate).WithMessage("End date must be greater than start date.")
                .Must(BeFuture).WithMessage("End date must be a future date.");
        }

        private bool BeTodayOrFuture(DateTime date)
        {
            return date.Date >= DateTime.UtcNow.Date;
        }

        private bool BeFuture(DateTime date)
        {
            return date.Date > DateTime.UtcNow.Date;
        }
    }
}
