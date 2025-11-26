using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Commands.Models
{
    public record AddSupplierCommand : IRequest<Response<string>>
    {
        public string Name { get; set; }
        public string? Notes { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public string? Email { get; set; }
    }
}
