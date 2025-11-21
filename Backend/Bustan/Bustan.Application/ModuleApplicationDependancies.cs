using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Bustan.Application
{
    public static class ModuleApplicationDependancies
    {
        public static IServiceCollection AddCoreDependencies(this IServiceCollection services)
        {
            //Configuration Of Mediator
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));
            
            return services;
        }
    }
}
