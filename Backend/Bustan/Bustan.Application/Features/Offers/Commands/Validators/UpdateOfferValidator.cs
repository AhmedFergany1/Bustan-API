using Bustan.Application.Features.Offers.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using Bustan.Domain.Enum;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Offers.Commands.Validators
{
    public class UpdateOfferValidator : AbstractValidator<UpdateOfferCommand>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public UpdateOfferValidator(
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
            RuleFor(s => s.Title)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                .MaximumLength(50).WithMessage(_stringLocalizer[SharedResourceKeys.TitleLength]);

            RuleFor(s => s.Description)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                .MaximumLength(200).WithMessage(_stringLocalizer[SharedResourceKeys.DescriptionLength]);

            RuleFor(s => s.Discount)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
                .NotNull().WithMessage(_stringLocalizer[SharedResourceKeys.Required])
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
                    .MustAsync(async (id, _) => await _unit.CategoryService.IsExistAsync(id))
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
