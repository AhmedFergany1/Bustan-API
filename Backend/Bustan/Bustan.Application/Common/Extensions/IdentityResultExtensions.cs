using FluentValidation;
using FluentValidation.Results;
using Microsoft.AspNetCore.Identity;

namespace Bustan.Application.Common.Extensions
{
    public static class IdentityResultExtensions
    {
        public static void ThrowIfFailed(this IdentityResult result)
        {
            if (result.Succeeded)
                return;

            var failures = result.Errors
                .Select(e => new ValidationFailure(MapErrorCode(e.Code),
                    e.Description))
                .ToList();

            throw new ValidationException(failures);
        }

        private static string MapErrorCode(string code)
        {
            if (code.Contains("Password", StringComparison.OrdinalIgnoreCase))
                return "Password";

            if (code.Contains("Email", StringComparison.OrdinalIgnoreCase))
                return "Email";

            if (code.Contains("UserName", StringComparison.OrdinalIgnoreCase))
                return "UserName";

            if (code.Contains("Role", StringComparison.OrdinalIgnoreCase))
                return "Role";

            return "General";
        }
    }

}
