using Bustan.Application.Features.Carts.Queries.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.Suppliers.Queries.Validators
{
    public class GetSuppliersPaginatedValidator 
        : AbstractValidator<GetCartItemsPaginatedByUserId>
    {
        public GetSuppliersPaginatedValidator(
            IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.PageNumber)
            .GreaterThan(0)
            .WithMessage(localizer[SharedResourceKeys.PageNumber]);

            RuleFor(x => x.PageSize)
                .InclusiveBetween(1, 50)
                .WithMessage(localizer[SharedResourceKeys.PageSize]);
        }
    }
}
