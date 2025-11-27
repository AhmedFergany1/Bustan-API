using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.AppUsers.Queries.Results;
using MediatR;
using System.Text.Json.Serialization;


namespace Bustan.Application.Features.AppUsers.Queries.Models
{
    public record GetAppUserPaginatedQuery : IRequest<PaginatedResult<AppUserDto>>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public string OrderField { get; set; } = "createdat";
        public string OrderBy { get; set; } = "desc";
        public string? SearchTerm { get; set; }

        [JsonIgnore]
        public bool? IsBlocked { get; set; } = false;
    }
}
