using Bustan.Application.Interfaces.IServices;
using Bustan.Domain.Helpers;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Bustan.Infrastructure.Implementations.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var email = new MimeMessage();

            // Sender
            email.From.Add(new MailboxAddress(_settings.SenderName, _settings.SenderEmail));

            // Receiver
            email.To.Add(new MailboxAddress(toEmail, toEmail));

            email.Subject = subject;

            // Body
            var builder = new BodyBuilder
            {
                HtmlBody = htmlBody
            };
            email.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            try
            {
                var secureOption = _settings.UseSSL
                    ? SecureSocketOptions.SslOnConnect
                    : (_settings.UseStartTls ? SecureSocketOptions.StartTls : SecureSocketOptions.StartTlsWhenAvailable);

                await smtp.ConnectAsync(_settings.Host, _settings.Port, secureOption);

                await smtp.AuthenticateAsync(_settings.Username, _settings.Password);

                await smtp.SendAsync(email);
            }
            finally
            {
                await smtp.DisconnectAsync(true);
            }
        }
    }
}