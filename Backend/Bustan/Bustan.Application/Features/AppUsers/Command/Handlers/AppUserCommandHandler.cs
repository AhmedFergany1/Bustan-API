using AutoMapper;
using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Extensions;
using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using Bustan.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.AppUsers.Command.Handlers
{
    public class AppUserCommandHandler : ResponseHandler,
        IRequestHandler<UpdateAppUserCommand, Response<string>>,
        IRequestHandler<DeleteAppUserCommand, Response<string>>,
        IRequestHandler<SoftDeleteAppUserCommand, Response<string>>,
        IRequestHandler<BlockAndUnBlockAppUserByIdCommand, Response<string>>
    {
        private readonly IAppUserService _userService;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;
        private readonly ICurrentUserService _currentUserService;

        public AppUserCommandHandler(
            IAppUserService userService,
            IMapper mapper,
            UserManager<AppUser> userManager,
            IStringLocalizer<SharedResources> stringLocalizer,
            ICurrentUserService currentUserService)
        {
            _userService = userService;
            _mapper = mapper;
            _userManager = userManager;
            _stringLocalizer = stringLocalizer;
            _currentUserService = currentUserService;
        }
        public async Task<Response<string>> Handle(
            UpdateAppUserCommand request, CancellationToken cancellationToken)
        {
            var currentUserId = _currentUserService.UserId;

            var appUser = _userManager.Users.FirstOrDefault(u => 
                u.Id == currentUserId);
            
            if (appUser == null)
                return NotFound<string>(_stringLocalizer
                    [SharedResourceKeys.UserNotFound]);

            var exist = await _userService
                .IsUserNameExistAsync(request.UserName, appUser.Id);

            if (exist)
                return BadRequest<string>(_stringLocalizer
                    [SharedResourceKeys.UserNameAlreadyExists]);

            _mapper.Map(request, appUser);
            var result = await _userManager.UpdateAsync(appUser);

            result.ThrowIfFailed();

            return Success(appUser.Id, _stringLocalizer
                [SharedResourceKeys.UserUpdated]);
        }

        public async Task<Response<string>> Handle(
            DeleteAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => 
                u.Id == request.Id);

            if (appUser == null)
                return NotFound<string>(_stringLocalizer
                    [SharedResourceKeys.UserNotFound]);

            var result = await _userManager.DeleteAsync(appUser);

            result.ThrowIfFailed();

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.UserDeleted]);
        }
        public async Task<Response<string>> Handle(
            SoftDeleteAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => 
                u.Id == request.Id);

            if (appUser == null)
                return NotFound<string>(_stringLocalizer
                    [SharedResourceKeys.UserNotFound]);

            appUser.IsDeleted = true;
            var result = await _userManager.UpdateAsync(appUser);

            result.ThrowIfFailed();

            return Deleted<string>(_stringLocalizer
                [SharedResourceKeys.UserDeleted]);
        }

        public async Task<Response<string>> Handle(
            BlockAndUnBlockAppUserByIdCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users
                .FirstOrDefault(u => u.Id == request.Id);

            if (appUser == null)
                return NotFound<string>(
                    _stringLocalizer[SharedResourceKeys.UserNotFound]);

            await _userService.BlockAndUnBlockAppUser(appUser, request.Block);

            if(request.Block)
                return Success(appUser.Id, 
                    _stringLocalizer[SharedResourceKeys.UserBlocked]);

            return Success(appUser.Id, 
                _stringLocalizer[SharedResourceKeys.UserUnBlocked]);
        }
    }
}
