using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Resources;
using Bustan.Domain.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Localization;
using IAuthenticationService = Bustan.Application.Interfaces.IServices.IAuthenticationService;

namespace Bustan.Application.Features.Authentication.Commands.Handlers
{
    public class AuthenticationCommandHandler : ResponseHandler,
        IRequestHandler<RegisterAppUserCommand, Response<string>>,
        IRequestHandler<SignInCommand, Response<string>>,
        IRequestHandler<ResendConfirmationRequestCommand, Response<string>>

    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IAuthenticationService _authenticationService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public AuthenticationCommandHandler(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IAuthenticationService authenticationService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _authenticationService = authenticationService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(
            RegisterAppUserCommand request, CancellationToken cancellationToken)
        {
            var result = await _authenticationService
                .RegisterUserAsync(request);

            if (result == null)
                return BadRequest<string>(_stringLocalizer[SharedResourceKeys.RegistrationFailed]);

            return Created(result, _stringLocalizer[SharedResourceKeys.RegistrationSuccess]);
        }
        public async Task<Response<string>> Handle(
            SignInCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.UserNameOrEmail) ??
                await _userManager.FindByNameAsync(request.UserNameOrEmail);

            if (user == null)
                return BadRequest<string>(_stringLocalizer[SharedResourceKeys.InvalidCredentials]);

           var result = await _signInManager
                .CheckPasswordSignInAsync(user, request.Password, false);

            if(!result.Succeeded)
                return BadRequest<string>(_stringLocalizer[SharedResourceKeys.InvalidCredentials]);

            var roles = await _userManager.GetRolesAsync(user);

            var token = _authenticationService.GetJWTTokenAsync(user, roles);

            return Success(token, _stringLocalizer[SharedResourceKeys.SignInSuccess]);
        }

        public async Task<Response<string>> Handle(
            ResendConfirmationRequestCommand request, CancellationToken cancellationToken)
        {
            var result = await _authenticationService
                .ResendConfirmationAsync(request.Email);

            return result switch
            {
                "EmailNotFound" => Success("",
                                        _stringLocalizer[SharedResourceKeys
                                        .EmailNotFoundOrConfirmedReConfirmation]),
                "EmailConfirmedAlready" => Success("",
                                        _stringLocalizer[SharedResourceKeys
                                        .EmailNotFoundOrConfirmedReConfirmation]),
                "EmailSendFailed" => Fail<string>(_stringLocalizer[SharedResourceKeys
                                        .EmailSendFailedReConfirmation]),
                _ => Success("",_stringLocalizer[SharedResourceKeys
                                .EmailNotFoundOrConfirmedReConfirmation]),
            };
        }
    }
}
