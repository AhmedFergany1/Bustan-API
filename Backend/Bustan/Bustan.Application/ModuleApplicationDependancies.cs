using Bustan.Application.Behaviors;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Mappings.AppUsers;
using Bustan.Application.Mappings.CartItems;
using Bustan.Application.Mappings.Carts;
using Bustan.Application.Mappings.Categories;
using Bustan.Application.Mappings.OfferProducts;
using Bustan.Application.Mappings.Offers;
using Bustan.Application.Mappings.ProductImages;
using Bustan.Application.Mappings.Products;
using Bustan.Application.Mappings.Suppliers;
using Bustan.Application.Mappings.WishListProducts;
using Bustan.Application.Mappings.WishLists;
using Bustan.Domain.Helpers;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Bustan.Application
{
    public static class ModuleApplicationDependancies
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(op =>
            {
                op.AddProfile<ProductProfile>();
                op.AddProfile<CategoryProfile>();
                op.AddProfile<SupplierProfile>();
                op.AddProfile<AppUserProfile>();
                op.AddProfile<CartItemProfile>();
                op.AddProfile<CartProfile>();
                op.AddProfile<WishListProductProfile>();
                op.AddProfile<WishListProfile>();
                op.AddProfile<OfferProfile>();
                op.AddProfile<OfferProductProfile>();
                op.AddProfile<ProductImageProfile>();
            });

            //Configuration Of Mediator
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly()));

            //Configuration Of Fluent Validation behavior
            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());   
            services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));


            return services;
        }
    }
}
