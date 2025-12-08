using Bustan.Application.Interfaces.IServices;
using Bustan.Domain.Entities;
using Bustan.Domain.Helpers;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Bustan.Infrastructure
{
    public static class RegisterationServiceDependancies
    {
        public static IServiceCollection AddRegisterationService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentityCore<AppUser>(options => {
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequiredLength = 6;

                options.User.RequireUniqueEmail = true;
                options.User.AllowedUserNameCharacters =
                    "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKL" +
                    "MNOPQRSTUVWXYZ0123456789-._@+#*";

                options.SignIn.RequireConfirmedEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<BustanDbContext>()
            .AddSignInManager()          
            .AddDefaultTokenProviders();

            //JWT Authentication
            var jwtSettings = new JwtSettings();
            configuration.GetSection(nameof(jwtSettings)).Bind(jwtSettings);
            services.AddSingleton(jwtSettings);


            services.AddScoped<IAuthenticationService, AuthenticationService>();


            // HttpContextAccessor
            services.AddHttpContextAccessor();

            // IUrlHelper
            services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
            services.AddScoped<IUrlHelper>(serviceProvider =>
            {
                var actionContext = serviceProvider
                    .GetRequiredService<IActionContextAccessor>()
                    .ActionContext;

                var urlHelperFactory = serviceProvider
                    .GetRequiredService<IUrlHelperFactory>();

                return urlHelperFactory.GetUrlHelper(actionContext);
            });


            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
           .AddJwtBearer(x =>
           {

               x.RequireHttpsMetadata = false;
               x.SaveToken = true;
               x.TokenValidationParameters = new TokenValidationParameters
               {
                   ValidateIssuer = jwtSettings.ValidateIssuer,
                   ValidIssuers = [jwtSettings.Issuer],
                   ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
                   IssuerSigningKey = new SymmetricSecurityKey(
                       Encoding.ASCII.GetBytes(jwtSettings.Secret)),
                   ValidAudience = jwtSettings.Audience,
                   ValidateAudience = jwtSettings.ValidateAudience,
                   ValidateLifetime = jwtSettings.ValidateLifeTime,
                   RoleClaimType = ClaimTypes.Role
               };


               x.Events = new JwtBearerEvents
               {
                   OnChallenge = context =>
                   {
                       context.HandleResponse();

                       context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                       context.Response.ContentType = "application/json";

                       var response = new
                       {
                           StatusCode = 401,
                           Succeeded = false,
                           Message = "Unauthorized access. Please login first.",
                           Errors = (string?)null,
                           Data = (object?)null
                       };

                       return context.Response.WriteAsJsonAsync(response);
                   },

                   OnForbidden = context =>
                   {
                       context.Response.StatusCode = StatusCodes.Status403Forbidden;
                       context.Response.ContentType = "application/json";

                       var response = new
                       {
                           StatusCode = 403,
                           Succeeded = false,
                           Message = "You are not allowed to access this resource.",
                           Errors = (string?)null,
                           Data = (object?)null
                       };

                       return context.Response.WriteAsJsonAsync(response);
                   }
               };
           });

           return services;
        }
    }
}
