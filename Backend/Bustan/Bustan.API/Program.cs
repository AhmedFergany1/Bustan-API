using Bustan.API.Middlewares;
using Bustan.Application;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using Bustan.Infrastructure;
using Bustan.Infrastructure.Implementations.Services;
using Bustan.Infrastructure.SeedData;
using Microsoft.AspNetCore.Localization;
using Serilog;
using System.Globalization;
using System.Text.Json.Serialization;

namespace Bustan.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.Converters.Add(
                        new JsonStringEnumConverter());
                });



            builder.Services.AddOpenApi();

            #region Cors
            string txt = "Bustan";
            builder.Services.AddCors(op =>
            {
                op.AddPolicy(txt, builder =>
                {
                    builder.AllowAnyHeader();
                    builder.AllowAnyMethod();
                    builder.AllowAnyOrigin();
                });
            });
            #endregion

            builder.Services
                .AddApplication()
                .AddInfrastructure(builder.Configuration)
                .AddRegisterationService(builder.Configuration);

            builder.Services.AddScoped<IProductImageService, ProductImageService>();


            #region Localization
            builder.Services.AddLocalization();

            builder.Services
                .AddControllers()
                .AddViewLocalization()
                .AddDataAnnotationsLocalization(options =>
                {
                    options.DataAnnotationLocalizerProvider = (type, factory) =>
                        factory.Create(typeof(SharedResources));
                });
            #endregion


            #region Serilog Logging
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File(@"E:\Logs\app.log",
                    rollingInterval: RollingInterval.Day)
                .CreateLogger();

            builder.Host.UseSerilog();
            #endregion


            var app = builder.Build();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(op => op.SwaggerEndpoint("/openapi/v1.json", "v1"));

                using var scope = app.Services.CreateScope();
                await SeedDataArabic.InitializeAsync(scope.ServiceProvider);
            }

            #region localization
            // Supported Cultures
            var supportedCultures = new[] { "en-US", "ar-EG" };
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("ar-EG"),
                SupportedCultures = supportedCultures.Select(c => new CultureInfo(c)).ToList(),
                SupportedUICultures = supportedCultures.Select(c => new CultureInfo(c)).ToList()
            });
            #endregion

            app.UseStaticFiles();

            app.UseMiddleware<ErrorHandlerMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();

            app.UseCors(txt);
            app.MapControllers();

            app.Run();
        }
    }
}
