using Bustan.Application.Common.Bases;
using Bustan.Application.Features.Products.Queries.Results;
using MediatR;


namespace Bustan.Application.Features.Products.Queries.Models
{
    public record GetProductByIdQuery : IRequest<Response<ProductDto>>
    {
        public string Id { get; set; }
        public GetProductByIdQuery(string id)
        {
            Id = id;
        }
    }
}
