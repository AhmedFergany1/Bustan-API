using Bustan.Application.Features.Reviews.Commands.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Reviews.Commands.Validators
{
    public class EditReviewValidator : AbstractValidator<EditReviewCommand>
    {
        private readonly IStringLocalizer<SharedResources> _localizer;
        public EditReviewValidator(
            IStringLocalizer<SharedResources> localizer)
        {
            _localizer = localizer;
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(x => x.NewRating)
                .NotNull()
                .WithMessage(_localizer[SharedResourceKeys.Required,
                    SharedResourceKeys.Rating])
                .InclusiveBetween(1, 5)
                .WithMessage(_localizer[SharedResourceKeys.RatingInvalid]);

            RuleFor(x => x.NewComment)
                .MaximumLength(500)
                .WithMessage(_localizer[SharedResourceKeys.CommentInvalid]);
        }
    }
}
