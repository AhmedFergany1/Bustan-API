

namespace Bustan.Application.Interfaces.IServices
{
    public interface ICurrentUserService
    {
        string UserEmail { get; }
        string UserId { get; }
        bool IsAuthenticated { get; }
        bool IsAdmin { get; }
        string UserLanguage { get; }
    }
}
