

using Bustan.Application.Features.Contacts.Commands.Models;

namespace Bustan.Application.Interfaces.IServices
{
    public interface IContactService
    {
        bool SendContactMessage(SendContactMessageCommand command);
    }
}
