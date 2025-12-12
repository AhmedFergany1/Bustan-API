using Bustan.Application.AI.Analysis.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace Bustan.Application.AI.Analysis.Validators
{
    public class ProcessQuestionValidator
        : AbstractValidator<ProcessQuestionQuery>
    {
        public ProcessQuestionValidator(
            IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Question)
                .NotEmpty().WithMessage(
                    localizer[SharedResourceKeys.Empty, SharedResourceKeys.Question])
                .MinimumLength(5).WithMessage(
                    localizer[SharedResourceKeys.QuestionTooShort])
                .MaximumLength(300).WithMessage(
                    localizer[SharedResourceKeys.QuestionTooLong])
                .Must(NotContainRawSql).WithMessage(
                    localizer[SharedResourceKeys.QuestionContainsForbiddenSql]);
        }
        private bool NotContainRawSql(string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return true;

            var forbidden = new[]
            {
                "delete", "update", "insert", "drop", "alter", "truncate",
                "امسح", "تحديث", "إدراج", "حذف", "تقطيع", "تغيير"
            };

            return !forbidden.Any(f =>
                Regex.IsMatch(question, $@"\b{f}\b", RegexOptions.IgnoreCase));
        }
    }
}
