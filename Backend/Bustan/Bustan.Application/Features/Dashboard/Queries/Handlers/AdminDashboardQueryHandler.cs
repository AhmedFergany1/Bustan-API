using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Dashboard.Queries.Models;
using Bustan.Application.Features.Dashboard.Queries.Results;
using Bustan.Application.Interfaces.IServices;
using Bustan.Application.Resources;
using MediatR;
using Microsoft.Extensions.Localization;


namespace Bustan.Application.Features.Dashboard.Queries.Handlers
{
    public class AdminDashboardQueryHandler : ResponseHandler,
        IRequestHandler<AdminDashboardQuery, Response<DashboardStatisticsDto>>
    {
        private readonly IDashboardService _dashboardService;
        private readonly IStringLocalizer<SharedResources> _localizer;
        public AdminDashboardQueryHandler(
            IDashboardService dashboardService,
            IStringLocalizer<SharedResources> localizer)
        {
            _dashboardService = dashboardService;
            _localizer = localizer;
        }
        public async Task<Response<DashboardStatisticsDto>> Handle(
            AdminDashboardQuery request, CancellationToken cancellationToken)
        {
            var result = await _dashboardService
                .GetDashboardAsync();

            return Success(result, 
                _localizer[SharedResourceKeys.DataRetrievedSuccessfully]);
        }
    }
}
