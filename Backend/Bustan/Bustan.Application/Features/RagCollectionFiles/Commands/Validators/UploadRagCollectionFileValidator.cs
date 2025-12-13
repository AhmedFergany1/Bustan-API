using Bustan.Application.AI.RAG.Models;
using Bustan.Application.Features.RagCollectionFiles.Commands.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Localization;
using System.Text;

namespace Bustan.Application.Features.RagCollectionFiles.Commands.Validators
{
    public class UploadRagCollectionFileValidator 
        : AbstractValidator<UploadRagCollectionFileCommand>
    {
        private static readonly string[] AllowedExtensions = new[] { ".txt", ".md" };
        private static readonly string[] ReservedNames = new[] { "default", "system", "chroma" };

        
        public UploadRagCollectionFileValidator(
            IStringLocalizer<SharedResources> localizer, IRagCollectionService collectionService,
            IRagCollectionFileService fileService)
        {
            // FILE VALIDATION
            RuleFor(x => x.File)
                .NotNull().WithMessage(
                    localizer[SharedResourceKeys.Required, SharedResourceKeys.File])
                .DependentRules(() =>
                {
                    RuleFor(x => x.File.Length)
                        .GreaterThan(0).WithMessage(
                        localizer[SharedResourceKeys.Empty, SharedResourceKeys.File]);

                    RuleFor(x => x.File.FileName)
                        .Must(HaveValidExtension)
                        .WithMessage(localizer[SharedResourceKeys.FileInvalidExtension]);

                    RuleFor(x => x.File.Length)
                        .LessThanOrEqualTo(1 * 1024 * 1024) // 1 MB
                        .WithMessage(localizer[SharedResourceKeys.FileMaxSizeExceeded]);

                    RuleFor(x => x.File)
                        .Must(BeUtf8Encoded)
                        .WithMessage(localizer[SharedResourceKeys.FileInvalidEncoding]);
                });

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage(localizer[SharedResourceKeys.FNameRequired])
                .NotNull().WithMessage(localizer[SharedResourceKeys.FNameRequired]);
                
            RuleFor(f => f.RagCollectionId)
               .MustAsync(async (ragCollectionId, cancellation) =>
               {
                   return await collectionService.IsExistAsync(ragCollectionId);
               }).WithMessage(localizer[SharedResourceKeys.CollectionIDNotFound]);

            RuleFor(f => f.Name)
               .MustAsync(async (model, Name, cancellation) =>
               {
                   return !await fileService.IsNameExistInCollectionAsync(model.Name, model.RagCollectionId);
               }).WithMessage(localizer[SharedResourceKeys.FileNameAlreadyExists]);
        }

        private bool HaveValidExtension(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();
            return AllowedExtensions.Contains(ext);
        }

        private bool BeUtf8Encoded(IFormFile file)
        {
            try
            {
                using var reader = new StreamReader(
                    file.OpenReadStream(), Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: true, leaveOpen: true);
                reader.Peek();
                return reader.CurrentEncoding == Encoding.UTF8 ||
                    reader.CurrentEncoding.EncodingName.Contains("UTF-8");
            }
            catch
            {
                return false;
            }
        }
    }
}