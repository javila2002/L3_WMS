using L3_WMS.Shared.Code.Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace L3_WMS.Shared.Code
{
    public class EmailService
    {
        private readonly EmailSettings _emailSettings;
        //TODO: Investigar como configurar OAuth ya que solo gmail aceptó el app password, Outlook si crea los app passwords pero ya no parece aceptarlos como autenticación válida.
        // Adicionalmente, hay que averiguar porque los mails se mandan directo al spam y si podemos evitarlo.
        private readonly SmtpClient _smtpClient;

        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
            _smtpClient = new SmtpClient(_emailSettings.SmtpServer)
            {
                Port = 587,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_emailSettings.FromEmail, _emailSettings.AppPassword),
                EnableSsl = true
            };
        }

        public async Task SendEmailAsync(string subject, string body)
        {
            var mailMessage = new MailMessage(_emailSettings.FromEmail, _emailSettings.ToEmail, subject, body);
            await _smtpClient.SendMailAsync(mailMessage);
        }
    }
}
