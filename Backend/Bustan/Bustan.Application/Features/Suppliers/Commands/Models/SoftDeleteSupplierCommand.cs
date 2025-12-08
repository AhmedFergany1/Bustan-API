using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Commands.Models
{
    public class SoftDeleteSupplierCommand : IRequest<Response<string>>
    {
        public string Id { get; set; }
        public SoftDeleteSupplierCommand(string id)
        {
            Id = id;
        }
    }
}
