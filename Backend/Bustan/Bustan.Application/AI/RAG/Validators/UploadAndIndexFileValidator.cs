//using Bustan.Application.AI.RAG.Models;
//using Bustan.Application.Resources;
//using FluentValidation;
//using Microsoft.AspNetCore.Http;
//using Microsoft.Extensions.Localization;
//using System.Text;

//namespace Bustan.Application.AI.RAG.Validators
//{
//    public class UploadAndIndexFileValidator 
//        : AbstractValidator<UploadAndIndexFileQuery>
//    {
//        private static readonly string[] AllowedExtensions = new[] { ".txt", ".md" };
//        private static readonly string[] ReservedNames = new[] { "default", "system", "chroma" };

//        public UploadAndIndexFileValidator(
//            IStringLocalizer<SharedResources> localizer)
//        {
//            // FILE VALIDATION
//            RuleFor(x => x.File)
//                .NotNull().WithMessage(
//                    localizer[SharedResourceKeys.Required, SharedResourceKeys.File])
//                .DependentRules(() =>
//                {
//                    RuleFor(x => x.File.Length)
//                        .GreaterThan(0).WithMessage(
//                        localizer[SharedResourceKeys.Empty, SharedResourceKeys.File]);

//                    RuleFor(x => x.File.FileName)
//                        .Must(HaveValidExtension)
//                        .WithMessage(localizer[SharedResourceKeys.FileInvalidExtension]);

//                    RuleFor(x => x.File.Length)
//                        .LessThanOrEqualTo(1 * 1024 * 1024) // 1 MB
//                        .WithMessage(localizer[SharedResourceKeys.FileMaxSizeExceeded]);

//                    RuleFor(x => x.File)
//                        .Must(BeUtf8Encoded)
//                        .WithMessage(localizer[SharedResourceKeys.FileInvalidEncoding]);
//                });

//            // COLLECTION NAME VALIDATION
//            RuleFor(x => x.CollectionName)
//                .NotEmpty().WithMessage(localizer[SharedResourceKeys.CollectionNameRequired])
//                .Length(3, 40).WithMessage(localizer[SharedResourceKeys.CollectionLength])
//                .Matches("^[A-Za-z0-9_-]+$").WithMessage(localizer[SharedResourceKeys.CollectionNameAllowedChars])
//                .Must(x => !x.Contains(" ")).WithMessage(localizer[SharedResourceKeys.CollectionNameNoSpaces])
//                .Must(x => !ReservedNames.Contains(x.ToLower()))
//                .WithMessage(localizer[SharedResourceKeys.CollectionNameReserved]);
//        }

//        private bool HaveValidExtension(string fileName)
//        {
//            var ext = Path.GetExtension(fileName).ToLower();
//            return AllowedExtensions.Contains(ext);
//        }

//        private bool BeUtf8Encoded(IFormFile file)
//        {
//            try
//            {
//                using var reader = new StreamReader(
//                    file.OpenReadStream(), Encoding.UTF8,
//                    detectEncodingFromByteOrderMarks: true, leaveOpen: true);
//                reader.Peek(); 
//                return reader.CurrentEncoding == Encoding.UTF8 ||
//                    reader.CurrentEncoding.EncodingName.Contains("UTF-8");
//            }
//            catch
//            {
//                return false;
//            }
//        }
//    }
//}