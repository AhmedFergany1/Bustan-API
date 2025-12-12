using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Authentication.Queries.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;

namespace Bustan.Application.Features.Authentication.Queries.Handlers
{
    public class AuthenticationQueryHandler : ResponseHandler,
        IRequestHandler<ConfirmEmailQuery, Response<string>>
    {
        private readonly IAuthenticationService _authenticationService;
        private readonly IStringLocalizer<SharedResources> _stringLocalizer;

        public AuthenticationQueryHandler(
            IAuthenticationService authenticationService,
            IStringLocalizer<SharedResources> stringLocalizer)
        {
            _authenticationService = authenticationService;
            _stringLocalizer = stringLocalizer;
        }
        public async Task<Response<string>> Handle(
            ConfirmEmailQuery request, CancellationToken cancellationToken)
        {
            var result = await _authenticationService
                .ConfirmEmailAsync(request);

            if(result == "Failed")
                return Fail<string>(_stringLocalizer[SharedResourceKeys.EmailConfirmationFailed]);

            return Success(request.UserId, _stringLocalizer[SharedResourceKeys.EmailConfirmed]);
        }
    }
}
