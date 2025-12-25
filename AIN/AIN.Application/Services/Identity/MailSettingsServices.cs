using AIN.Core.Contracts.Services.Identity;
using AIN.Core.Entities.Identity;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using MailKit.Security;

namespace AIN.Application.Services.Identity
{
    public class MailSettingsServices : IMailSettingsServices
    {
        private MailSettings _options;

        public MailSettingsServices(IOptions<MailSettings> options)
        {
            _options = options.Value;
        }
        public async Task SendOtpEmailAsync(Email email)
        {
            var mail = new MimeMessage
            {
                Sender = MailboxAddress.Parse(_options.Email),
                Subject = email.Subject  
            };

            mail.From.Add(new MailboxAddress(_options.DisplayName, _options.Email));

            mail.To.Add(MailboxAddress.Parse(email.To));

            // Body 
            var builder = new BodyBuilder();
            builder.HtmlBody = email.Body;

            mail.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();

            // Open Connect
            smtp.Connect(_options.Host, _options.Port, SecureSocketOptions.StartTls);

            await smtp.AuthenticateAsync(_options.Email,_options.Password);

            smtp.Send(mail);

           await smtp.DisconnectAsync(true);
        }

    }
}
