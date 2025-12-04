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
        IRequestHandler<BlockAndUnBlockAppUserByIdCommand, Response<string>>
    {
        private readonly IAppUserService _userService;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public AppUserCommandHandler(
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
        public async Task<Response<string>> Handle(UpdateAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == request.Id);
            
            if (appUser == null)
                return NotFound<string>(_stringLocalizer[SharedResourceKeys.UserNotFound]);

            _mapper.Map(request, appUser);
            var result = await _userManager.UpdateAsync(appUser);

            result.ThrowIfFailed();

            return Success(appUser.Id, _stringLocalizer[SharedResourceKeys.UserUpdated]);
        }

        public async Task<Response<string>> Handle(DeleteAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == request.Id);

            if (appUser == null)
                return NotFound<string>(_stringLocalizer[SharedResourceKeys.UserNotFound]);

            _mapper.Map(request, appUser);

            var result = await _userManager.DeleteAsync(appUser);

            result.ThrowIfFailed();

            return Deleted<string>(_stringLocalizer[SharedResourceKeys.UserDeleted]);
        }

        public async Task<Response<string>> Handle(BlockAndUnBlockAppUserByIdCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == request.Id);

            if (appUser == null)
                return NotFound<string>(_stringLocalizer[SharedResourceKeys.UserNotFound]);

            await _userService.BlockAndUnBlockAppUser(appUser, request.Block);

            if(request.Block)
                return Success(appUser.Id, _stringLocalizer[SharedResourceKeys.UserBlocked]);

            return Success(appUser.Id, _stringLocalizer[SharedResourceKeys.UserUnBlocked]);
        }
    }
}
