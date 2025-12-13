using Bustan.Application.Behaviors;
using Bustan.Application.Mappings.AIChat;
using Bustan.Application.Mappings.AppUsers;
using Bustan.Application.Mappings.Authentication;
using Bustan.Application.Mappings.CartItems;
using Bustan.Application.Mappings.Carts;
using Bustan.Application.Mappings.Categories;
using Bustan.Application.Mappings.OfferProducts;
using Bustan.Application.Mappings.Offers;
using Bustan.Application.Mappings.Orders;
using Bustan.Application.Mappings.ProductImages;
using Bustan.Application.Mappings.Products;
using Bustan.Application.Mappings.RagCollectionFiles;
using Bustan.Application.Mappings.RagCollections;
using Bustan.Application.Mappings.Reviews;
using Bustan.Application.Mappings.Suppliers;
using Bustan.Application.Mappings.WishListProducts;
using Bustan.Application.Mappings.WishLists;
using FluentValidation;
using MediatR;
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
                op.AddProfile<AuthenticationProfile>();
                op.AddProfile<OrderProfile>();
                op.AddProfile<ReviewProfile>();
                op.AddProfile<AIChatProfile>();
                op.AddProfile<RagCollectionProfile>();
                op.AddProfile<RagCollectionFileProfile>();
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
