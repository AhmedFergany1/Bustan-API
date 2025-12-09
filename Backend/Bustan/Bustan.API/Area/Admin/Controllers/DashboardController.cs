using Bustan.API.Controllers.Base;
using Bustan.Application.Features.Dashboard.Queries.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bustan.API.Area.Admin.Controllers
{
    [ApiController]
    [Area("Admin")]
    [Route("api/v1/[area]/dashboard")]
    [Authorize(Roles = "Admin")]
    public class DashboardController : AppControllerBase
    {
        [HttpGet("statistics")]
        public async Task<IActionResult> GetDashboardStatisticsAsync()
        {
            var response = await Mediator.Send(new AdminDashboardQuery());
            return NewResult(response);
        }
    }
}
