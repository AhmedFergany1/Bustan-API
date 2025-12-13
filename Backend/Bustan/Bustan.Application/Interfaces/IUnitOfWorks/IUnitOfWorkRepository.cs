using Bustan.Application.Interfaces.IRepositories;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bustan.Application.Interfaces.IUnitOfWorks
{
    public interface IUnitOfWorkRepository : IDisposable
    {
        IProductRepository ProductRepository { get; }
        IAppUserRepository AppUserRepository { get; }
        ICategoryRepository CategoryRepository { get; }
        ICartRepository CartRepository { get; }
        ICartItemRepository CartItemRepository { get; }
        IOfferRepository OfferRepository { get; }
        IOfferProductRepository OfferProductRepository { get; }
        IOrderRepository OrderRepository { get; }
        IOrderItemRepository OrderItemRepository { get; }
        ISupplierRepository SupplierRepository { get; }
        IProductImageRepository ProductImageRepository { get; }
        IReviewRepository ReviewRepository { get; }
        IWishlistProductRepository WishlistProductRepository { get; }
        IWishlistRepository WishlistRepository { get; }
        IUserHistoryRepository UserHistoryRepository { get; }
        IAdminHistoryRepository AdminHistoryRepository { get; }
        IRagCollectionRepository RagCollectionRepository { get; }
        IRagCollectionFilesRepository RagCollectionFilesRepository { get; }
        Task<IDbContextTransaction> BeginTransactionAsync();
        Task<int> CompleteAsync();
    }
}
