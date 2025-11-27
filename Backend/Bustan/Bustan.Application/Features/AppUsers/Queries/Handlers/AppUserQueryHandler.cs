using AutoMapper;
using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Bustan.Application.Features.AppUsers.Queries.Results;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Bustan.Application.Features.AppUsers.Queries.Handlers
{
    public class AppUserQueryHandler : ResponseHandler,
        IRequestHandler<GetAppUserByIdQuery, Response<AppUserDto>>,
        IRequestHandler<GetAppUserPaginatedQuery, PaginatedResult<AppUserDto>>

    {
        private readonly IUnitOfWorkService _unit;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public AppUserQueryHandler
            (IUnitOfWorkService unit, IMapper mapper, UserManager<AppUser> userManager)
        {
            _unit = unit;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task<Response<AppUserDto>> Handle(GetAppUserByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await _userManager.FindByIdAsync(request.Id);

            if (appUser == null)
                return NotFound<AppUserDto>("AppUser not found");

            var appUserDto = _mapper.Map<AppUserDto>(appUser);

            return Success(appUserDto, "AppUser retrieved successfully");
        }

        public Task<PaginatedResult<AppUserDto>> Handle(GetAppUserPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginatedAppUsers = _unit.AppUserService
                .GetAppUserDtoPaginatedResponse(request, request.IsBlocked);

            return paginatedAppUsers;
        }
    }
}
