

using Bustan.Application.Features.Dashboard.Queries.Results;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IDashboardService
    {
        Task<DashboardStatisticsDto> GetDashboardAsync();
    }
}
