using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Orders.Commands.Validators
{
    public class AddOrderValidator : AbstractValidator<AddOrderCommand>
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public AddOrderValidator(
            IProductService productService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _productService = productService;
            _stringLocalizer = stringLocalizer;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(x => x.Address)
                .NotEmpty()
                .WithMessage(_stringLocalizer[SharedResourceKeys.OrderAddressRequired])
                .MaximumLength(500)
                .WithMessage(_stringLocalizer[SharedResourceKeys.OrderAddressInValid]);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .WithMessage(_stringLocalizer[SharedResourceKeys.PhoneNumberRequired])
                .Matches(@"^\+?[1-9]\d{1,14}$")
                .WithMessage(_stringLocalizer[SharedResourceKeys.PhoneNumberInValid]);

            RuleFor(x => x.DeliveryFee)
                .GreaterThanOrEqualTo(0)
                .WithMessage(_stringLocalizer[SharedResourceKeys.DeliveryFee]);

            RuleFor(x => x.OrderItems)
                .NotEmpty()
                .WithMessage(_stringLocalizer[SharedResourceKeys.OrderItemsRequired]);
        }
        public void ApplyCustomValidationRules()
        {
            RuleForEach(x => x.OrderItems).ChildRules(orderItem =>
            {
                orderItem.RuleFor(oi => oi.ProductId)
                    .MustAsync(async (productId, cancellation) =>
                    {
                        return await _productService.IsExistAsync(productId);
                    })
                    .WithMessage(_stringLocalizer[SharedResourceKeys.ProductIdNotFound]);

                orderItem.RuleFor(oi => oi.Quantity)
                    .GreaterThan(0)
                    .WithMessage(_stringLocalizer[SharedResourceKeys.QuantityInValid]);
            });
        }

    }
}
