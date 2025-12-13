

using Bustan.Application.Features.RagCollecton.Commands.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.RagCollecton.Commands.Validators
{
    public class AddRagCollectionCommandValidator
        : AbstractValidator<AddRagCollectionCommand>
    {
        private static readonly string[] ReservedNames = ["default", "system", "chroma"];

        public AddRagCollectionCommandValidator(
            IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(c => c.Name)
               .NotEmpty().WithMessage(localizer[SharedResourceKeys.CollectionNameRequired])
               .Length(3, 40).WithMessage(localizer[SharedResourceKeys.CollectionLength])
               .Matches("^[A-Za-z0-9_-]+$").WithMessage(localizer[SharedResourceKeys.CollectionNameAllowedChars])
               .Must(x => !x.Contains(" ")).WithMessage(localizer[SharedResourceKeys.CollectionNameNoSpaces])
               .Must(x => !ReservedNames.Contains(x.ToLower()))
               .WithMessage(localizer[SharedResourceKeys.CollectionNameReserved]);

            RuleFor(c => c.Description)
                 .MaximumLength(500).WithMessage(
                localizer[SharedResourceKeys.DescriptionLength]);
        }
    }
}
