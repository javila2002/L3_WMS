using L3_WMS.Shared.Services;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace L3_WMS.Web.Services
{
    public class EmailService:IEmailService
    {
        private readonly IConfiguration _config;
        //TODO: Investigar como configurar OAuth ya que solo gmail aceptó el app password, Outlook si crea los app passwords pero ya no parece aceptarlos como autenticación válida.
        // Adicionalmente, hay que averiguar porque los mails se mandan directo al spam y si podemos evitarlo.
        private readonly SmtpClient _smtpClient;

        public EmailService(IConfiguration config)
        {
            _config = config;
            _smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(_config["AppEmailAuth:Email"], _config["AppEmailAuth:AppPassword"]),
                EnableSsl = true
            };
            _config = config;
        }

        public async Task<bool> SendEmailAsync(string subject, string body)
        {
            try
            {
                var mailMessage = new MailMessage(_config["AppEmailAuth:Email"]!, _config["AppEmailAuth:ToEmail"]!, subject, body);
                await _smtpClient.SendMailAsync(mailMessage);
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                
                return false;
            }
        }
    }
}
