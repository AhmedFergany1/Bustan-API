using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Reviews.Commands.Validators
{
    public class AddReviewValidator : AbstractValidator<AddReviewCommand>
    {
        private readonly IProductService _productService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        public AddReviewValidator(
            IProductService productService,
            IStringLocalizer<SharedResources> localizer)
        {
            _productService = productService;
            _localizer = localizer;
            ApplyValidationRules();
            ApplyCustomValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(x => x.ProductId)
             .NotEmpty()
             .WithMessage(_localizer[SharedResourceKeys.Empty,
                SharedResourceKeys.Product]);

            RuleFor(x => x.Rating)
                .NotNull()
                .WithMessage(_localizer[SharedResourceKeys.Required,
                    SharedResourceKeys.Rating])
                .InclusiveBetween(1, 5)
                .WithMessage(_localizer[SharedResourceKeys.RatingInvalid]);

            RuleFor(x => x.Comment)
                .MaximumLength(500)
                .WithMessage(_localizer[SharedResourceKeys.CommentInvalid]);
        }

        public void ApplyCustomValidationRules()
        { 
            RuleFor(x => x.ProductId)
                .MustAsync(async (productId, cancellationToken) =>
                {
                    return await _productService
                        .IsExistAsync(productId);
                })
                .WithMessage(_localizer[SharedResourceKeys.NotFound,
                    SharedResourceKeys.Product]);
        }
    }
}
