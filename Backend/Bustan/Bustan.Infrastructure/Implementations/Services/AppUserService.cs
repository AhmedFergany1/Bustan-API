using AutoMapper;
using AutoMapper.QueryableExtensions;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Bustan.Application.Features.AppUsers.Queries.Results;
using Bustan.Application.Features.Suppliers.Queries.Models;
using Bustan.Application.Features.Suppliers.Queries.Results;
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

        public async Task<bool> IsNameExistAsync(string name, string? id = null)
        {
            if (id is not null)
            {
                return await _unit.AppUserRepository
                .IsExistAsync(c => c.UserName!.Contains(name) && c.Id != id);
            }
            return await _unit.AppUserRepository
                .IsExistAsync(c => c.UserName!.Contains(name));
        }
        public async Task<bool> IsEmailExistAsync(string email, string? id = null)
        {
            if (id is not null)
            {
                return await _unit.AppUserRepository
                .IsExistAsync(c => c.Email!.Contains(email) && c.Id != id);
            }
            return await _unit.AppUserRepository
                .IsExistAsync(c => c.Email!.Contains(email));
        }

        public async Task PostRegister(AppUser appUser)
        {
            var cart = new Cart
            {
                AppUserId = appUser.Id,
                TotalPrice = 0,
            };

            var wishList = new Wishlist
            {
                AppUserId = appUser.Id,
            };

            await _unit.CartRepository.AddAsync(cart);
            await _unit.WishlistRepository.AddAsync(wishList);
            await _unit.CompleteAsync();
        }

        public async Task<PaginatedResult<AppUserDto>> GetAppUserDtoPaginatedResponse
            (GetAppUserPaginatedQuery request, bool? isBlocked = null)
        {
            var term = request.SearchTerm?.Trim();

            IQueryable<AppUser> queryableAppUsers = _unit.AppUserRepository.FindAllAsQuarable(p =>
                // isBlocked (true/false/null)
                (isBlocked == null || p.IsBlocked == isBlocked) &&
                (
                    string.IsNullOrWhiteSpace(term) ||
                    p.FName.StartsWith(term) ||
                    p.LName.StartsWith(term) ||
                    p.UserName!.StartsWith(term) ||
                    p.Email!.StartsWith(term) ||
                    p.PhoneNumber.StartsWith(term) ||
                    p.City.StartsWith(term)
                )
            );

            queryableAppUsers = (request.OrderField.Trim().ToLower(), request.OrderBy.Trim().ToLower()) switch
            {
                ("name", "asc") => queryableAppUsers.OrderBy(s => s.FName),
                ("name", "desc") => queryableAppUsers.OrderByDescending(s => s.FName),
                ("username", "asc") => queryableAppUsers.OrderBy(s => s.UserName),
                ("username", "desc") => queryableAppUsers.OrderByDescending(s => s.UserName),
                ("email", "asc") => queryableAppUsers.OrderBy(s => s.Email),
                ("email", "desc") => queryableAppUsers.OrderByDescending(s => s.Email),
                ("phone", "asc") => queryableAppUsers.OrderBy(s => s.PhoneNumber),
                ("phone", "desc") => queryableAppUsers.OrderByDescending(s => s.PhoneNumber),
                ("city", "asc") => queryableAppUsers.OrderBy(s => s.City),
                ("city", "desc") => queryableAppUsers.OrderByDescending(s => s.City),
                ("createdat", "asc") => queryableAppUsers.OrderBy(s => s.CreatedAt),
                ("createdat", "desc") => queryableAppUsers.OrderByDescending(s => s.CreatedAt),
                ("updatedat", "asc") => queryableAppUsers.OrderBy(s => s.UpdatedAt),
                ("updatedat", "desc") => queryableAppUsers.OrderByDescending(s => s.UpdatedAt),
                _ => queryableAppUsers.OrderBy(s => s.CreatedAt),
            };

            return await queryableAppUsers
                .ProjectTo<AppUserDto>(_mapper.ConfigurationProvider)
                .ToPaginatedListAsync(request.PageNumber, request.PageSize);
        }


        public async Task BlockAndUnBlockAppUser(AppUser user, bool block = true)
        {
            user.IsBlocked = block;
            _unit.AppUserRepository.Update(user);
            await _unit.CompleteAsync();
        }
    }
}
