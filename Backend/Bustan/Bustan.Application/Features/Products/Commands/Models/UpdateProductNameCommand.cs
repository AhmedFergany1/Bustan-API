using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;

namespace Bustan.Application.Features.Products.Commands.Models
{
    public class UpdateProductNameCommand
        : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string ProductId { get; set; } = string.Empty;
        public string Name { get; set; }
    }
}
