using Bustan.Application.Interfaces.IRepositories;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Infrastructure.Contexts;
using Bustan.Infrastructure.Implementations.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Bustan.Infrastructure.Implementations.UnitOfWorks
{
    public class UnitOfWorkRepository: IUnitOfWorkRepository
    {
        private readonly BustanDbContext _context;
        public UnitOfWorkRepository(BustanDbContext context)
        {
            _context = context;
        }

        private IProductRepository productRepository;
        public IProductRepository ProductRepository
        {
            get
            {
                return productRepository ??= new ProductRepository(_context);
            }
        }
        private IProductImageRepository productImageRepository;
        public IProductImageRepository ProductImageRepository
        {
            get
            {
                return productImageRepository ??= new ProductImageRepository(_context);
            }
        }
        private ICategoryRepository categoryRepository;
        public ICategoryRepository CategoryRepository
        {
            get
            {
                return categoryRepository ??= new CategoryRepository(_context);
            }
        }
        private IAppUserRepository appUserRepository;
        public IAppUserRepository AppUserRepository
        {
            get
            {
                return appUserRepository ??= new AppUserRepository(_context);
            }
        }
        private IOfferRepository offerRepository;
        public IOfferRepository OfferRepository
        {
            get
            {
                return offerRepository ??= new OfferRepository(_context);
            }
        }
        private IOfferProductRepository offerProductRepository;
        public IOfferProductRepository OfferProductRepository
        {
            get
            {
                return offerProductRepository ??= new OfferProductRepository(_context);
            }
        }
        private IOrderRepository orderRepository;
        public IOrderRepository OrderRepository
        {
            get
            {
                return orderRepository ??= new OrderRepository(_context);
            }
        }
        private IOrderItemRepository orderItemRepository;
        public IOrderItemRepository OrderItemRepository
        {
            get
            {
                return orderItemRepository ??= new OrderItemRepository(_context);
            }
        }
        private ISupplierRepository supplierRepository;
        public ISupplierRepository SupplierRepository
        {
            get
            {
                return supplierRepository ??= new SupplierRepository(_context);
            }
        }
        private IReviewRepository reviewRepository;
        public IReviewRepository ReviewRepository
        {
            get
            {
                return reviewRepository ??= new ReviewRepository(_context);
            }
        }
        private IWishlistRepository wishlistRepository;
        public IWishlistRepository WishlistRepository
        {
            get
            {
                return wishlistRepository ??= new WishlistRepository(_context);
            }
        }
        private IWishlistProductRepository wishlistProductRepository;
        public IWishlistProductRepository WishlistProductRepository
        {
            get
            {
                return wishlistProductRepository ??= new WishlistProductRepository(_context);
            }
        }
        private ICartRepository cartRepository;
        public ICartRepository CartRepository
        {
            get
            {
                return cartRepository ??= new CartRepository(_context);
            }
        }
        private ICartItemRepository cartItemRepository;
        public ICartItemRepository CartItemRepository
        {
            get
            {
                return cartItemRepository ??= new CartItemRepository(_context);
            }
        }
        private IUserHistoryRepository userHistoryRepository;
        public IUserHistoryRepository UserHistoryRepository
        {
            get
            {
                return userHistoryRepository ??= new UserHistoryRepository(_context);
            }
        }
        private IAdminHistoryRepository adminHistoryRepository;
        public IAdminHistoryRepository AdminHistoryRepository
        {
            get
            {
                return adminHistoryRepository ??= new AdminHistoryRepository(_context);
            }
        }
        private IRagCollectionRepository ragCollectionRepository;
        public IRagCollectionRepository RagCollectionRepository
        {
            get
            {
                return ragCollectionRepository ??= new RagCollectionRepository(_context);
            }
        }
        private IRagCollectionFilesRepository ragCollectionFilesRepository;
        public IRagCollectionFilesRepository RagCollectionFilesRepository
        {
            get
            {
                return ragCollectionFilesRepository ??= new RagCollectionFilesRepository(_context);
            }
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _context.Database.BeginTransactionAsync();
        }

        public async Task<int> CompleteAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
