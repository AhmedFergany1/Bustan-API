using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Dashboard.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Dashboard.Queries.Models
{
    public class AdminDashboardQuery 
        : IRequest<Response<DashboardStatisticsDto>>
    {
    }
}
