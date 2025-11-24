using Bustan.Application.Behaviors;
using FluentValidation;
using MediatR;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Bustan.Application
{
    public static class ModuleApplicationDependancies
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            //Configuration Of Mediator
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));

            //Configuration Of Fluent Validation behavior
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());   
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

            return services;
        }
    }
}
