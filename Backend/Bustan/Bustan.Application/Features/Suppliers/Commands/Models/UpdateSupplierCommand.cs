using Bustan.Application.Common.Bases;
using MediatR;
using System.Text.Json.Serialization;


namespace Bustan.Application.Features.Suppliers.Commands.Models
{
    public record UpdateSupplierCommand : IRequest<Response<string>>
    {
        [JsonIgnore]
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; }
        public string? Notes { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string? Email { get; set; }
    }
}
