using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Bustan.Application.Features.AppUsers.Queries.Results;
using Bustan.Domain.Entities;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IAppUserService
    {
        Task<bool> IsUserNameExistAsync(string name, string? id = null);
        Task<bool> IsExistAsync(string id);
        Task<bool> IsEmailExistAsync(string email, string? id = null);
        Task<PaginatedResult<AppUserDto>> GetAppUserDtoPaginatedResponse(
            BaseGetUsersPaginatedQuery request, bool? isblocked = false);
        Task BlockAndUnBlockAppUser(AppUser user, bool block = true);
    }
}
