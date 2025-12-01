using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Authentication.Queries.Models;
using Bustan.Application.Interfaces.IServices;
using MediatR;

namespace Bustan.Application.Features.Authentication.Queries.Handlers
{
    public class AuthenticationQueryHandler : ResponseHandler,
        IRequestHandler<ConfirmEmailQuery, Response<string>>
    {
        private readonly IAuthenticationService _authenticationService;

        public AuthenticationQueryHandler(IAuthenticationService authenticationService)
        {
            _authenticationService = authenticationService;
        }
        public async Task<Response<string>> Handle(ConfirmEmailQuery request, CancellationToken cancellationToken)
        {
            var result = await _authenticationService.ConfirmEmailAsync(request);

            if(result == "Failed")
                return Fail<string>("Failed to confirm Email. Please try again later.");

            return Success(request.UserId ,"Email Confirmed Successfully");
        }
    }
}
