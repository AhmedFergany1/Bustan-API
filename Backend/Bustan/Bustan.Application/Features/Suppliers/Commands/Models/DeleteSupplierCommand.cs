using Bustan.Application.Common.Bases;
using MediatR;

namespace Bustan.Application.Features.Suppliers.Commands.Models
{
    public class DeleteSupplierCommand : IRequest<Response<string>>
    {
        public string Id { get; set; }
        public DeleteSupplierCommand(string id)
        {
            Id = id;
        }
    }
}
