using Bustan.Application.Features.Orders.Commands.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Orders.Commands.Validators
{
    public class UploadInvoicePdfValidator: AbstractValidator<UploadInvoicePdfCommand>
    {
        private readonly int _maxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB
        private readonly IStringLocalizer<SharedResources> _localizer;
        public UploadInvoicePdfValidator(
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _localizer = stringLocalizer;
            ApplyValidationRules();
        }

        public void ApplyValidationRules()
        {
            RuleFor(x => x.PdfFile)
                .NotNull().WithMessage(_localizer[SharedResourceKeys.Required,
                    _localizer[SharedResourceKeys.File]])
                .Must(file => file != null && file.ContentType == "application/pdf")
                .WithMessage(_localizer[SharedResourceKeys.FilePdfInvalid]);

            RuleFor(x => x.PdfFile)
                .Must(file => file != null && file.Length <= _maxFileSizeInBytes)
                .WithMessage(_localizer[SharedResourceKeys.FileLength]);
        }
    }
}
