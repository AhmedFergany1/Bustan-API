using Bustan.Application.Features.Contacts.Commands.Models;
using Bustan.Application.Interfaces.IServices;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class ContactService: IContactService
    {
        private readonly IEmailService _emailService;

        public ContactService(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public bool SendContactMessage(SendContactMessageCommand command)
        {
            try
            {
                _ = Task.Run(async () =>
                {
                    var body = $@"
                    <h2>New Contact Message</h2>

                    <p><strong>Name:</strong> {command.Name}</p>
                    <p><strong>Phone Number:</strong> {command.PhoneNumber}</p>
                    <p><strong>Address:</strong> {command.Address}</p>

                    <h3>Message:</h3>
                    <p style=""white-space: pre-line; border-left: 4px solid #ddd; padding-left: 10px;"">
                        {command.Message}
                    </p>

                    <br/>

                    <p style=""color: gray; font-size: 12px;"">
                        This message was sent via the Contact Us form in your system.
                    </p>";

                    await _emailService
                        .SendEmailAsync(
                        "ahmedferganyhegazy@gmail.com",
                        "Contact us Bustan message",
                        body);
                });

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
