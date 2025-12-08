using Bustan.Application.Interfaces.IServices;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public CurrentUserService(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public string UserEmail =>
            _contextAccessor.HttpContext?
                .User?
                .FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        public string UserId =>
            _contextAccessor.HttpContext?
                .User?
                .FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public bool IsAuthenticated =>
            _contextAccessor.HttpContext?
                .User?.Identity?.IsAuthenticated ?? false;

        public bool IsAdmin =>
            _contextAccessor.HttpContext?
                .User?
                .IsInRole("Admin") ?? false;

        public string UserLanguage =>
            _contextAccessor.HttpContext?
                .Request?
                .Headers["Accept-Language"].ToString() ?? "ar-EG";

    }
}
