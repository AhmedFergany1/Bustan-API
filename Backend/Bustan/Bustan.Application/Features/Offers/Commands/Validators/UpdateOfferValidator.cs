using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using Bustan.Domain.Enum;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Offers.Commands.Validators
{
    public class UpdateOfferValidator : AbstractValidator<UpdateOfferCommand>
    {
        private readonly ICategoryService _categoryService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public UpdateOfferValidator(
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
            RuleFor(s => s.Title)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.Title]])
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required, _stringLocalizer[SharedResourceKeys.Title]])
                .MaximumLength(50).WithMessage(_stringLocalizer[SharedResourceKeys.TitleLength]);

            RuleFor(s => s.Description)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.Description]])
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required, _stringLocalizer[SharedResourceKeys.Description]])
                .MaximumLength(200).WithMessage(_stringLocalizer[SharedResourceKeys.DescriptionLength]);

            RuleFor(s => s.Discount)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Empty, _stringLocalizer[SharedResourceKeys.Discount]])
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required, _stringLocalizer[SharedResourceKeys.Discount]])
                .GreaterThan(0).WithMessage(_stringLocalizer[SharedResourceKeys.DescountLength])
                .LessThanOrEqualTo(100).WithMessage(_stringLocalizer[SharedResourceKeys.DescountLength]);

            RuleFor(o => o.Type)
                .IsInEnum().WithMessage(_stringLocalizer[SharedResourceKeys.InValidOfferType]);

        }
        public void ApplyCustomValidationRules()
        {
            When(o => o.Type == OfferType.Category, () =>
            {
                RuleFor(o => o.CategoryId)
                    .NotEmpty().NotNull()
                    .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryRequiredForCategoryOffer])
                    .MustAsync(async (id, _) => await _categoryService.IsExistAsync(id))
                    .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryNotFound]);
            });

            When(o => o.Type == OfferType.General, () =>
            {
                RuleFor(o => o.CategoryId)
                    .Empty()
                    .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryMustBeEmptyForGeneralOffer]);
            });

            When(o => o.Type == OfferType.OnlyProduct, () =>
            {
                RuleFor(o => o.CategoryId)
                    .Empty()
                    .WithMessage(_stringLocalizer[SharedResourceKeys.CategoryMustBeEmptyForOnlyProductOffer]);
            });

            RuleFor(o => o.StartDate)
               .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.StartDateRequired])
               .Must(BeTodayOrFuture).WithMessage(_stringLocalizer[SharedResourceKeys.StartDateMustBeTodayOrFuture]);

            RuleFor(o => o.EndDate)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.EndDateRequired])
                .GreaterThan(o => o.StartDate).WithMessage(_stringLocalizer[SharedResourceKeys.EndDateMustBeGreaterThanStart])
                .Must(BeFuture).WithMessage(_stringLocalizer[SharedResourceKeys.EndDateMustBeFuture]);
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
