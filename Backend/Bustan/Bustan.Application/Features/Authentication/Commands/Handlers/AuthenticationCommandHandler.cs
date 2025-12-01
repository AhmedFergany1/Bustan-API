using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using IAuthenticationService = Bustan.Application.Interfaces.IServices.IAuthenticationService;

namespace Bustan.Application.Features.Authentication.Commands.Handlers
{
    public class AuthenticationCommandHandler : ResponseHandler,
        IRequestHandler<SignInCommand, Response<string>>
    {
        private readonly IUnitOfWorkService _unit;
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationCommandHandler(
            IUnitOfWorkService unit,
            UserManager<AppUser> userManager, SignInManager<AppUser> signInManager,
            IAuthenticationService authenticationService)
        {
            _unit = unit;
            _userManager = userManager;
            _signInManager = signInManager;
            _authenticationService = authenticationService;
        }
        public async Task<Response<string>> Handle(SignInCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.UserNameOrEmail) ??
                await _userManager.FindByNameAsync(request.UserNameOrEmail);

            if (user == null)
                return BadRequest<string>("User Name or password invalid");

           var result = await _signInManager
                .CheckPasswordSignInAsync(user, request.Password, false);

            if(!result.Succeeded)
                return BadRequest<string>("User Name or password invalid");

            var roles = await _userManager.GetRolesAsync(user);

            var token = _authenticationService.GetJWTTokenAsync(user, roles);

            return Success(token, "Sign in successfully");
        }
    }
}
