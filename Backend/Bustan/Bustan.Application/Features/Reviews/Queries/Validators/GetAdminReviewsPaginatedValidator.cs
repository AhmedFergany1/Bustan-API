using Bustan.Application.Features.Reviews.Queries.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.Reviews.Queries.Validators
{
    public class GetAdminReviewsPaginatedValidator : AbstractValidator<GetAdminReviewsPaginatedQuery>
    {
        public GetAdminReviewsPaginatedValidator(
            IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.PageNumber)
                .GreaterThan(0)
                .WithMessage(localizer[SharedResourceKeys.PageNumber]);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50)
                .WithMessage(localizer[SharedResourceKeys.PageSize]);

            RuleFor(x => x)
                .Must(x => !x.FromDate.HasValue || !x.ToDate.HasValue
                    || x.FromDate <= x.ToDate)
                .WithMessage(localizer[SharedResourceKeys.FromDateToDate]);
        }
    }
}
