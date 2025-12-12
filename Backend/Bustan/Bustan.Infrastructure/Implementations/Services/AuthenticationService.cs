using AutoMapper;
using Bustan.Application.Common.Exceptions;
using Bustan.Application.Common.Extensions;
using Bustan.Application.Features.Authentication.Commands.Models;
using Bustan.Application.Features.Authentication.Queries.Models;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Domain.Helpers;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Text;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly IUnitOfWorkRepository _unit;
        private readonly IMapper _mapper;
        private readonly UserManager<AppUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IUrlHelper _urlHelper;
        private readonly JwtSettings _jwtSettings;

        public AuthenticationService(IUnitOfWorkRepository unit,
            IMapper mapper,
            UserManager<AppUser> userManager,
            IHttpContextAccessor httpContextAccessor,
            IEmailService emailService,
            IUrlHelper urlHelper,
            JwtSettings jwtSettings)
        {
            _unit = unit;
            _mapper = mapper;
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
            _emailService = emailService;
            _urlHelper = urlHelper;
            _jwtSettings = jwtSettings;
        }

        public async Task<string?> RegisterUserAsync(
            RegisterAppUserCommand command)
        {
            var appUser = _mapper.Map<AppUser>(command);

            using var trans = await _unit.BeginTransactionAsync();
            try
            {
                var createResult = await _userManager
                    .CreateAsync(appUser, command.Password);
                createResult.ThrowIfFailed();

                var roleResult = await _userManager
                    .AddToRoleAsync(appUser, "User");
                roleResult.ThrowIfFailed();

                await PostRegister(appUser);

                var code = await _userManager
                    .GenerateEmailConfirmationTokenAsync(appUser);

                var encodedCode = WebUtility.UrlEncode(code);

                var confirmUrl = GetConfirmReturnUrl(appUser.Id, encodedCode);

                // queue email sending (simulate background queue)
                _ = Task.Run(async () =>
                {
                    var body = $@"Hi {appUser.FName},<br/><br/>
                          Please confirm your email by clicking 
                          <a href=""{confirmUrl}"">this link</a>.";

                    await _emailService
                    .SendEmailAsync(appUser.Email, "Confirm Your Email", body);
                });

                await trans.CommitAsync();

                return appUser.Id;
                //return response.Success("Registration successful. Please confirm your email.");
            }
            catch (ValidationException)
            {
                throw;
            }
            catch
            {
                await trans.RollbackAsync();

                return null;
                //Console.WriteLine("RegisterUser Error: " + ex.Message);
                //return response.BadRequest<string>("Registration failed. Please try again.");
            }
        }

        private async Task PostRegister(AppUser appUser)
        {
            var cart = new Cart
            {
                AppUserId = appUser.Id,
                TotalPrice = 0,
            };

            var wishList = new Wishlist
            {
                AppUserId = appUser.Id,
            };

            await _unit.CartRepository.AddAsync(cart);
            await _unit.WishlistRepository.AddAsync(wishList);
            await _unit.CompleteAsync();
        }

        private string GetConfirmReturnUrl(string userId, string encodedCode)
        {
            return $"http://localhost:4200/confirm-email?userId={userId}" +
                $"&code={encodedCode}";
            //var request = _httpContextAccessor.HttpContext.Request;

            // Generates: https://localhost:4200/confirm-email?userId=...&code=...
            //var action = _urlHelper.Action(
            //    "ConfirmEmail",
            //    "Authentication",
            //    new { userId, code }
            //);

            //return $"{request.Scheme}://{request.Host}{action}";
            //return $"{request.Scheme}://localhost:4200/confirm-email?userId={userId}&code={code}";
        }

        public async Task<string> ConfirmEmailAsync(ConfirmEmailQuery query)
        {
            var user = await _userManager.FindByIdAsync(query.UserId) ??
                throw new NotFoundException("User", query.UserId);

            var result = await _userManager
                .ConfirmEmailAsync(user, query.Code);

            if (!result.Succeeded)
                return "Failed";

            return "Success";
        }

        public async Task<string> ResendConfirmationAsync(string email)
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
                return "EmailNotFound";
            

            if (await _userManager.IsEmailConfirmedAsync(user))
                return "EmailConfirmedAlready";

            var code = await _userManager
                .GenerateEmailConfirmationTokenAsync(user);
            //var encodedToken = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            //var frontendUrl = $"https://app.example.com/confirm-email?userId={user.Id}&token={Uri.EscapeDataString(encodedToken)}";
            
            var confirmUrl = GetConfirmReturnUrl(user.Id, code);

            try
            {
                _ = Task.Run(async () =>
                {
                    var body = $@"Hi {user.FName},<br/><br/>
                              Please confirm your email by clicking 
                              <a href=""{confirmUrl}"">this link</a>.";

                    await _emailService
                    .SendEmailAsync(user.Email!, "Confirm Your Email", body);
                });
            }catch
            {
                return "EmailSendFailed";
            }

            return "EmailSent";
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
