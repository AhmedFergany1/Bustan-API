using AutoMapper;
using Bustan.Application.Common.Bases;
using Bustan.Application.Common.Extensions;
using Bustan.Application.Features.AppUsers.Command.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Bustan.Application.Features.AppUsers.Command.Handlers
{
    public class AppUserCommandHandler : ResponseHandler,
        IRequestHandler<AddAppUserCommand, Response<string>>,
        IRequestHandler<UpdateAppUserCommand, Response<string>>,
        IRequestHandler<DeleteAppUserCommand, Response<string>>,
        IRequestHandler<BlockAndUnBlockAppUserByIdCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;

        public AppUserCommandHandler
            (IUnitOfWorkService unit, IMapper mapper, UserManager<AppUser> userManager)
        {
            _unit = unit;
            _mapper = mapper;
            _userManager = userManager;
        }
        public async Task<Response<string>> Handle(AddAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = _mapper.Map<AppUser>(request);

            var result = await _userManager.CreateAsync(appUser, request.Password);

            result.ThrowIfFailed();

            await _userManager.AddToRoleAsync(appUser, "User");

            await _unit.AppUserService.PostRegister(appUser);

            return Success(appUser.Id, "User created successfully");
        }

        public async Task<Response<string>> Handle(UpdateAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == request.Id);
            
            if (appUser == null)
                return NotFound<string>("User not found");

            _mapper.Map(request, appUser);
            var result = await _userManager.UpdateAsync(appUser);

            result.ThrowIfFailed();

            return Success(appUser.Id, "User updated successfully");
        }

        public async Task<Response<string>> Handle(DeleteAppUserCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == request.Id);

            if (appUser == null)
                return NotFound<string>("User not found");

            _mapper.Map(request, appUser);

            var result = await _userManager.DeleteAsync(appUser);

            result.ThrowIfFailed();

            return Deleted<string>("User deleted successfully");
        }

        public async Task<Response<string>> Handle(BlockAndUnBlockAppUserByIdCommand request, CancellationToken cancellationToken)
        {
            var appUser = _userManager.Users.FirstOrDefault(u => u.Id == request.Id);

            if (appUser == null)
                return NotFound<string>("User not found");

            await _unit.AppUserService.BlockAndUnBlockAppUser(appUser, request.Block);

            return Success(appUser.Id, $"User {(request.Block ? "blocked": "unblocked")} successfully");
        }
    }
}
