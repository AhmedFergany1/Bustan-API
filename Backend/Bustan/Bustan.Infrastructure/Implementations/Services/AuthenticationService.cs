using Bustan.Application.Interfaces.IServices;
using Bustan.Domain.Entities;
using Bustan.Domain.Helpers;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly JwtSettings _jwtSettings;

        public AuthenticationService(JwtSettings jwtSettings)
        {
            _jwtSettings = jwtSettings;
        }
        public string GetJWTTokenAsync(AppUser appUser, IList<string>? roles)
        {
            var claims = CreateClaims(appUser, roles);

            var key = new SymmetricSecurityKey(
                Encoding.ASCII.GetBytes(_jwtSettings.Secret));

            var signingCredintial = new SigningCredentials(
                key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                _jwtSettings.Issuer,
                _jwtSettings.Audience,
                claims,
                expires: DateTime.Now.AddDays(_jwtSettings.AccessTokenExpireDate),
                signingCredentials: signingCredintial
            );

            var accessToken = new JwtSecurityTokenHandler()
                .WriteToken(token);

            return accessToken;
        }

        private List<Claim> CreateClaims(AppUser appUser, IList<string>? roles)
        {
            var claims = new List<Claim>()
            {
                new(ClaimTypes.NameIdentifier, appUser.Id),
                new(ClaimTypes.Name, $"{appUser.FName} {appUser.LName}"),
                new(ClaimTypes.Email, appUser.Email),
                new(nameof(UserClaimModel.UserName), appUser.UserName),
            };

            if (roles != null)
            {
                foreach (var role in roles)
                {
                    claims.Add(new(ClaimTypes.Role, role));
                }
            }

            return claims;
        }
    }
}
