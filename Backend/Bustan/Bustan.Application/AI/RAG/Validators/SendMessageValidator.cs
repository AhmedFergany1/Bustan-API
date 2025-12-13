using Bustan.Application.AI.RAG.Models;
using Bustan.Application.Resources;
using FluentValidation;
using Microsoft.Extensions.Localization;
using System.Text.RegularExpressions;

namespace Bustan.Application.AI.RAG.Validators
{
    public class SendMessageValidator 
        : AbstractValidator<SendChatMessageQuery>
    {
        public SendMessageValidator(
            IStringLocalizer<SharedResources> localizer)
        {
            RuleFor(x => x.Message)
                .NotEmpty().WithMessage(
                    localizer[SharedResourceKeys.Empty, SharedResourceKeys.Question])
                .MinimumLength(2).WithMessage(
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
