using Bustan.Application.AI.Analysis.IServices;
using Bustan.Application.AI.RAG.IServices;
using Bustan.Application.AI.RAG.Queue;
using Bustan.Application.Background;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Helpers;
using Bustan.Infrastructure.AI.Analysis.Services;
using Bustan.Infrastructure.AI.RAG.Queue;
using Bustan.Infrastructure.AI.RAG.Services;
using Bustan.Infrastructure.Background;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Services;
using Bustan.Infrastructure.Implementations.UnitOfWorks;
using Bustan.Infrastructure.Persistence;
using Bustan.Infrastructure.SeedData;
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


            //services.AddScoped<IUnitOfWorkService, UnitOfWorkService>();
            services.AddScoped<IUnitOfWorkRepository, UnitOfWorkRepository>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IAppUserService, AppUserService>();
            services.AddScoped<ICartItemService, CartItemService>();
            services.AddScoped<ICartService, CartService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IOfferService, OfferService>();
            services.AddScoped<IOfferProductService, OfferProductService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IProductImageService, ProductImageService>();
            services.AddScoped<ISupplierService, SupplierService>();
            services.AddScoped<IWishListService, WishListService>();
            services.AddScoped<IWishListProductService, WishListProductService>();
            services.AddScoped<IReviewService, ReviewService>();
            services.AddScoped<IProductRatingService, ProductRatingService>();
            services.AddScoped<IDashboardService, DashboardService>();
            
            services.AddScoped<IRagCollectionService, RagCollectionService>();
            services.AddScoped<IRagCollectionFileService, RagCollectionFileService>();



            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();

            // AI Services
            services.AddScoped<IAIService, AIService>();
            services.AddScoped<ISqlExecutor, SqlExecutor>();
            services.AddHttpClient();

            // RAG Service
            services.AddScoped<IRagService, RagService>();


            // AI Chat Messages
            services.AddScoped<IUserHistoryService, UserHistoryService>();
            services.AddScoped<IAdminHistoryService, AdminHistoryService>();
            services.AddScoped<IProductSyncService, ProductSyncService>();
            services.AddScoped<IProductUpsertQueue, ProductUpsertQueue>();

            // Email Service 
            services.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
            services.AddScoped<IEmailService, EmailService>();

            // Background Task Queue
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHostedService<QueuedHostedService>();
            services.AddHostedService<ProductUpsertBackgroundService>();
            services.AddHostedService<ChromaSyncJob>();
            services.AddHostedService<ProductChromaSeeder>();


            return services;
        }
    }
}
