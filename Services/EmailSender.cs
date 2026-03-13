using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Richfood.Services
{
    public class SmtpOptions
    {
        public string Host { get; set; }
        public int Port { get; set; }
        public string User { get; set; }
        public string Pass { get; set; }
        public bool EnableSsl { get; set; }
    }

    public class EmailSender
    {
        private readonly SmtpOptions _options;

        public EmailSender(IOptions<SmtpOptions> options)
        {
            _options = options.Value;
        }

        public async Task SendEmailAsync(string to, string subject, string html)
        {
            using var client = new SmtpClient(_options.Host, _options.Port)
            {
                Credentials = new NetworkCredential(_options.User, _options.Pass),
                EnableSsl = _options.EnableSsl
            };

            var msg = new MailMessage(_options.User, to, subject, html) { IsBodyHtml = true };
            await client.SendMailAsync(msg);
        }
    }
}
