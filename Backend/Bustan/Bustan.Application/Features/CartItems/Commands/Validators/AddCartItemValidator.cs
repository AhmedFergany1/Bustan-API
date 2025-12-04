using Bustan.Application.Features.CartItems.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.CartItems.Commands.Validators
{
    public class AddCartItemValidator : AbstractValidator<AddCartItemCommand>
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;


        public AddCartItemValidator(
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
            RuleFor(ci => ci.Quantity)
                .NotEmpty().WithMessage(_stringLocalizer[SharedResourceKeys.QuantityRequired])
                .GreaterThanOrEqualTo(1).WithMessage(_stringLocalizer[SharedResourceKeys.QuantityInValid]);
        }
        public void ApplyCustomValidationRules()
        {
            RuleFor(ci => ci.ProductId)
                .MustAsync(async (productId, cancellation) =>
                {
                    return await _productService.IsExistAsync(productId);
                }).WithMessage(_stringLocalizer[SharedResourceKeys.ProductIdNotFound]);
        }
    }
}
