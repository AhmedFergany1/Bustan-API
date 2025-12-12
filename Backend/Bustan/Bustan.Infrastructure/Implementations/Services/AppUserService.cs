using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.AppUsers.Enums;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Bustan.Application.Features.AppUsers.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Infrastructure.Persistence.Extensions;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class AppUserService : IAppUserService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;

        public AppUserService(IUnitOfWorkRepository unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }
        public async Task<bool> IsExistAsync(string id)
        {
            return await _unit.AppUserRepository
                 .IsExistByIdAsync(id);
        }

        public async Task<bool> IsUserNameExistAsync(
            string name, string? id = null)
        {
            if (id is not null)
            {
                return await _unit.AppUserRepository
                .IsExistAsync(c => c.UserName!.Contains(name) && c.Id != id);
            }
            return await _unit.AppUserRepository
                .IsExistAsync(c => c.UserName!.Contains(name));
        }
        public async Task<bool> IsEmailExistAsync(
            string email, string? id = null)
        {
            if (id is not null)
            {
                return await _unit.AppUserRepository
                .IsExistAsync(c => c.Email!.Contains(email) && c.Id != id);
            }
            return await _unit.AppUserRepository
                .IsExistAsync(c => c.Email!.Contains(email));
        }

        public async Task<PaginatedResult<AppUserDto>> GetAppUserDtoPaginatedResponse
            (BaseGetUsersPaginatedQuery request, bool? isBlocked = null)
        {
            var term = request.SearchTerm?.Trim();

            IQueryable<AppUser> queryableAppUsers = _unit.AppUserRepository
                .FindAllAsQuarable(p =>
                // isBlocked (true/false/null)
                (isBlocked == null || p.IsBlocked == isBlocked) &&
                (
                    string.IsNullOrWhiteSpace(term) ||
                    p.FName.StartsWith(term) ||
                    p.LName.StartsWith(term) ||
                    p.UserName!.StartsWith(term) ||
                    p.Email!.StartsWith(term) ||
                    (!string.IsNullOrEmpty(p.PhoneNumber) && p.PhoneNumber
                        .StartsWith(term)) ||
                    p.City.StartsWith(term)
                )
            );

            queryableAppUsers = (request.OrderField, request.OrderBy) switch
            {
                (AppUsersSortField.UserName, SortDirection.Asc) => 
                    queryableAppUsers.OrderBy(s => s.UserName),
                (AppUsersSortField.UserName, SortDirection.Desc) => 
                    queryableAppUsers.OrderByDescending(s => s.UserName),

                (AppUsersSortField.Email, SortDirection.Asc) => 
                    queryableAppUsers.OrderBy(s => s.Email),
                (AppUsersSortField.Email, SortDirection.Desc) => 
                    queryableAppUsers.OrderByDescending(s => s.Email),

                (AppUsersSortField.City, SortDirection.Asc) => 
                    queryableAppUsers.OrderBy(s => s.City),
                (AppUsersSortField.City, SortDirection.Desc) => 
                    queryableAppUsers.OrderByDescending(s => s.City),

                (AppUsersSortField.CreatedAt, SortDirection.Asc) => 
                    queryableAppUsers.OrderBy(s => s.CreatedAt),
                (AppUsersSortField.CreatedAt, SortDirection.Desc) => 
                    queryableAppUsers.OrderByDescending(s => s.CreatedAt),

                (AppUsersSortField.UpdatedAt, SortDirection.Asc) => 
                    queryableAppUsers.OrderBy(s => s.UpdatedAt),
                (AppUsersSortField.UpdatedAt, SortDirection.Desc) => 
                    queryableAppUsers.OrderByDescending(s => s.UpdatedAt),

                _ => queryableAppUsers.OrderBy(s => s.CreatedAt),
            };

            return await queryableAppUsers
                .ProjectTo<AppUserDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);
        }


        public async Task BlockAndUnBlockAppUser(
            AppUser user, bool block = true)
        {
            user.IsBlocked = block;
            _unit.AppUserRepository.Update(user);
            await _unit.CompleteAsync();
        }

    }
}
