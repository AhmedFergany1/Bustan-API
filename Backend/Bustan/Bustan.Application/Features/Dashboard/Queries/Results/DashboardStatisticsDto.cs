

namespace Bustan.Application.Features.Dashboard.Queries.Results
{
    public class DashboardStatisticsDto
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int TotalProducts { get; set; }
        public int OutOfStockProducts { get; set; }
        public int InStockProducts { get; set; }
        public int TotalOrders { get; set; }
        public int CompletedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int TotalOffers { get; set; }
        public int ActiveOffers { get; set; }
        public int CommingOffers { get; set; }
        public int PendingReviews { get; set; }
        public int TotalReviews { get; set; }
        public int TotalCategories { get; set; }
        public int TotalSuppliers { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalInventory { get; set; }
    }
}
