using FluentValidation.Results;

namespace Bustan.Application.Common.Extensions
{
    public static class FluentValidationExtensions
    {
        public static Dictionary<string, List<string>> ToErrorDictionary(
            this IEnumerable<ValidationFailure> failures)
        {
            return failures
                .GroupBy(e => e.PropertyName)
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.ErrorMessage).ToList()
                );
        }
    }

}
