using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Entities;
using Bustan.Domain.Helpers;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Services;
using Bustan.Infrastructure.Implementations.UnitOfWorks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Bustan.Infrastructure
{
    public static class ModuleInfrastructureDependancies
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BustanDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    b => b.MigrationsAssembly(typeof(BustanDbContext).Assembly.FullName)));


            services.AddScoped<IUnitOfWorkRepository, UnitOfWorkRepository>();
            services.AddScoped<IUnitOfWorkService, UnitOfWorkService>();
            //services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IFileService, FileService>();


            return services;
        }
    }
}
