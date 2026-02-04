using System.Net;
using System.Net.Mail;

namespace BookGuide.API.Services
{
    public class SmtpEmailSender : IEmailSender
    {
        private readonly IConfiguration _config;

        public SmtpEmailSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendAsync(string to, string subject, string htmlBody)
        {
            var client = new SmtpClient(
                _config["Email:Host"],
                int.Parse(_config["Email:Port"])
            )
            {
                Credentials = new NetworkCredential(
                    _config["Email:User"],
                    _config["Email:Pass"]
                ),
                EnableSsl = true
            };

            var mail = new MailMessage
            {
                From = new MailAddress(
                    _config["Email:User"],
                    _config["Email:From"]
                ),
                Subject = subject,
                Body = htmlBody,
                IsBodyHtml = true
            };

            mail.To.Add(to);
            await client.SendMailAsync(mail);
        }
    }
}
