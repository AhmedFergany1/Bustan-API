using Bustan.Application.Features.Dashboard.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Interfaces.IUnitOfWorks;
using Bustan.Domain.Enum;
using Bustan.Domain.Enums;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWorkRepository _unit;
        public DashboardService(IUnitOfWorkRepository unit)
        {
            _unit = unit;
        }

        public async Task<DashboardStatisticsDto> GetDashboardAsync()
        {
            return new DashboardStatisticsDto
            {
                TotalUsers = await GetTotalUsersAsync(),
                ActiveUsers = await GetActiveUsersAsync(),
                TotalOrders = await GetTotalOrdersAsync(),
                TotalProducts = await GetTotalProductsAsync(),
                InStockProducts = await GetInStockProductsAsync(),
                OutOfStockProducts = await GetOutOfStockProductsAsync(),
                TotalOffers = await GetTotalOffersAsync(),
                ActiveOffers = await GetActiveOffersAsync(),
                CommingOffers = await GetCommingOffersAsync(),
                CompletedOrders = await GetCompletedOrdersAsync(),
                PendingOrders = await GetPendingOrdersAsync(),
                TotalReviews = await GetTotalReviewsAsync(),
                PendingReviews = await GetPendingReviewsAsync(),
                TotalCategories = await GetTotalCategoriesAsync(),
                TotalSuppliers = await GetTotalSuppliersAsync(),
                TotalRevenue = await GetTotalRevenueAsync(),
                TotalInventory = await GetTotalInventoryAsync()
            };
        }
        private async Task<int> GetTotalUsersAsync()
        {
            return await _unit.AppUserRepository.CountAsync();
        }
        private async Task<int> GetActiveUsersAsync()
        {
            return await _unit.AppUserRepository
                .CountAsync(u => !u.IsBlocked);
        }
        private async Task<int> GetTotalOrdersAsync()
        {
            return await _unit.OrderRepository.CountAsync();
        }
        private async Task<int> GetCompletedOrdersAsync()
        {
            return await _unit.OrderRepository
                .CountAsync(o => o.Status == OrderStatus.Delivered);
        }
        private async Task<int> GetTotalProductsAsync()
        {
            return await _unit.ProductRepository.CountAsync();
        }
        private async Task<int> GetTotalCategoriesAsync()
        {
            return await _unit.CategoryRepository.CountAsync();
        }
        private async Task<int> GetTotalSuppliersAsync()
        {
            return await _unit.SupplierRepository.CountAsync();
        }
        private async Task<int> GetTotalOffersAsync()
        {
            return await _unit.OfferRepository.CountAsync();
        }
        private async Task<int> GetActiveOffersAsync()
        {
            var now = DateTime.UtcNow;
            return await _unit.OfferRepository
                .CountAsync(o => o.StartDate <= now && o.EndDate > now);
        }
        private async Task<int> GetCommingOffersAsync()
        {
            var now = DateTime.UtcNow;
            return await _unit.OfferRepository
                .CountAsync(o => o.StartDate > now && o.EndDate > now);
        }
        private async Task<decimal> GetTotalRevenueAsync()
        {
            var orders = await _unit.OrderRepository
                .FindAllAsync(o => o.Status == OrderStatus.Delivered);
            return orders.Sum(o => o.FinalOrder);
        }
        private async Task<int> GetOutOfStockProductsAsync()
        {
            return await _unit.ProductRepository
                .CountAsync(p => p.InStock == 0);
        }
        private async Task<int> GetPendingOrdersAsync()
        {
            return await _unit.OrderRepository
                .CountAsync(o => o.Status == OrderStatus.Pending);
        }
        private async Task<int> GetTotalReviewsAsync()
        {
            return await _unit.ReviewRepository.CountAsync();
        }
        private async Task<int> GetPendingReviewsAsync()
        {
            return await _unit.ReviewRepository
                .CountAsync(r => r.Status == ReviewStatus.Pending);
        }
        private async Task<int> GetInStockProductsAsync()
        {
             return await _unit.ProductRepository
                .CountAsync(p => p.InStock > 0);
        }
        private async Task<int> GetTotalInventoryAsync()
        {
             var products = await _unit.ProductRepository
                .FindAllAsync(p => p.InStock > 0);

            return products.Sum(p => p.InStock);
        }
        
    }
}
