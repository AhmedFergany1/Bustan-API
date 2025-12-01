
using Bustan.API.Middlewares;
using Bustan.Application;
using Bustan.Application.Interfaces.IServices;
using Bustan.Infrastructure;
using Bustan.Infrastructure.Implementations.Services;
using Microsoft.Extensions.FileProviders;
using System.Reflection;

namespace Bustan.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();

            builder.Services.AddOpenApi();

            builder.Services
                .AddApplication()
                .AddInfrastructure(builder.Configuration)
                .AddRegisterationService(builder.Configuration);

            builder.Services.AddScoped<IProductImageService, ProductImageService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(op => op.SwaggerEndpoint("/openapi/v1.json", "v1"));
            }

            app.UseStaticFiles();


            app.UseMiddleware<ErrorHandlerMiddleware>();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
