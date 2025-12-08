using Bustan.Application.Common.Enums;
using Bustan.Application.Common.Pagination;
using Bustan.Application.Features.AppUsers.Enums;
using Bustan.Application.Features.AppUsers.Queries.Results;
using MediatR;


namespace Bustan.Application.Features.AppUsers.Queries.Models
{
    public record BaseGetUsersPaginatedQuery 
        : IRequest<PaginatedResult<AppUserDto>>
    {
        public int PageSize { get; set; }
        public int PageNumber { get; set; }
        public AppUsersSortField OrderField { get; set; } = 
            AppUsersSortField.CreatedAt;
        public SortDirection OrderBy { get; set; } = SortDirection.Desc;
        public string? SearchTerm { get; set; }
    }
}
