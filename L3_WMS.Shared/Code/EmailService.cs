using L3_WMS.Shared.Code.Config;
using Microsoft.Extensions.Options;
using MailKit.Net.Smtp;
using MailKit;
using MimeKit;

namespace L3_WMS.Shared.Code
{
    public class EmailService
    {
        private readonly EmailSettings _emailSettings;
        
        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            _emailSettings = emailSettings.Value;
        }


        /// <summary>
        /// Send Message following the From and To List.
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task SendEmailAsync(MessageProperties messageProperties)
        {
            MimeMessage message = new();
            message.From.Add(new MailboxAddress(string.Empty, messageProperties.From));
            foreach (var toAddress in messageProperties.To)
            {
                message.To.Add(new MailboxAddress(string.Empty, toAddress));
            }
            
            message.Subject = messageProperties.Subject;

            BodyBuilder messageBody = new();
            messageBody.TextBody = messageProperties.Content;

            message.Body = messageBody.ToMessageBody();

            SmtpClient smtpClient = new();

            //smtp config
            smtpClient.CheckCertificateRevocation = false;
            await smtpClient.ConnectAsync(
                _emailSettings.SmtpServer,
                _emailSettings.Port,
                MailKit.Security.SecureSocketOptions.StartTls);

            await smtpClient.AuthenticateAsync(
                _emailSettings.FromEmail,
                _emailSettings.AppPassword);

            await smtpClient.SendAsync(message);

            smtpClient.Disconnect(true);
        }


        /// <summary>
        /// Use this to send email to a defined email account. Message From and To list will be ignored.
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task SendEmailToSystemAsync(MessageProperties messageProperties)
        {
            messageProperties.From = _emailSettings.FromEmail;
            messageProperties.To.Clear();
            messageProperties.To.Add(_emailSettings.ToEmail);

            await SendEmailAsync(messageProperties);
        }
    }
}
