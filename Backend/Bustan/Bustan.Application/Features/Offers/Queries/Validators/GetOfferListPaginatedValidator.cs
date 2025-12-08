using Bustan.Application.Features.Offers.Queries.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.Offers.Queries.Validators
{
    public class GetOfferListPaginatedValidator 
        : AbstractValidator<GetOfferListPaginatedQuery>
    {
        public GetOfferListPaginatedValidator(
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
