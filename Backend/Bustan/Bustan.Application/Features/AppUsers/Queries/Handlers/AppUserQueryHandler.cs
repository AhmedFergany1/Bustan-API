using AutoMapper;
using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.AppUsers.Queries.Models;
using Bustan.Application.Features.AppUsers.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Application.Resources;
using Bustan.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.AppUsers.Queries.Handlers
{
    public class AppUserQueryHandler : ResponseHandler,
        IRequestHandler<GetAppUserByIdQuery, Response<AppUserDto>>,
        IRequestHandler<GetAppUserPaginatedQuery, PaginatedResult<AppUserDto>>

    {
        private readonly IAppUserService _userService;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public AppUserQueryHandler(
            IAppUserService userService,
            IMapper mapper,
            UserManager<AppUser> userManager,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _userService = userService;
            _mapper = mapper;
            _userManager = userManager;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<AppUserDto>> Handle(GetAppUserByIdQuery request, CancellationToken cancellationToken)
        {
            var appUser = await _userManager.FindByIdAsync(request.Id);

            if (appUser == null)
                return NotFound<AppUserDto>(_stringLocalizer[SharedResourceKeys.UserNotFound]);

            var appUserDto = _mapper.Map<AppUserDto>(appUser);

            return Success(appUserDto, _stringLocalizer[SharedResourceKeys.UserRetrieved]);
        }

        public Task<PaginatedResult<AppUserDto>> Handle(GetAppUserPaginatedQuery request, CancellationToken cancellationToken)
        {
            var paginatedAppUsers = _userService
                .GetAppUserDtoPaginatedResponse(request, request.IsBlocked);

            return paginatedAppUsers;
        }
    }
}
