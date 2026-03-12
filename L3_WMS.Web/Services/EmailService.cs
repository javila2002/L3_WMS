using L3_WMS.Shared.Services;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace L3_WMS.Web.Services
{
    public class EmailService:IEmailService
    {
        private readonly SmtpClient _smtpClient;

        public EmailService()
        {
            _smtpClient = new SmtpClient("smtp.tuservidor.com")
            {
                Port = 587,
                Credentials = new NetworkCredential("tuusuario@dominio.com", "tucontraseña"),
                EnableSsl = true
            };
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var mailMessage = new MailMessage("tuusuario@dominio.com", to, subject, body);
            await _smtpClient.SendMailAsync(mailMessage);
        }
    }
}
