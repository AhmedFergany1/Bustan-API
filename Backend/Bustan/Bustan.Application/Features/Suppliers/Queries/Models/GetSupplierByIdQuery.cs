using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Suppliers.Queries.Results;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Queries.Models
{
    public record GetSupplierByIdQuery: IRequest<Response<SupplierDto>>
    {
        public string Id { get; init; }
        public GetSupplierByIdQuery(string id)
        {
            Id = id;
        }
    }
}
