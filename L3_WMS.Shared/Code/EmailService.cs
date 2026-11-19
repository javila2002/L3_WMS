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
        public async Task<string> SendEmailAsync(MessageProperties messageProperties)
        {
            SmtpClient smtpClient = new();
            try
            {
                MimeMessage message = new();
                message.From.Add(new MailboxAddress(string.Empty, _emailSettings.FromEmail));

                foreach (var toAddress in messageProperties.To)
                {
                    message.To.Add(new MailboxAddress(string.Empty, toAddress));
                }

                message.Subject = messageProperties.Subject;

                BodyBuilder messageBody = new();
                if (messageProperties.IsHtml)
                {
                    messageBody.HtmlBody = messageProperties.Content;
                    messageBody.TextBody = System.Text.RegularExpressions.Regex
                        .Replace(messageProperties.Content, "<.*?>", string.Empty).Trim();
                }
                else
                {
                    messageBody.TextBody = messageProperties.Content;
                }

                message.Body = messageBody.ToMessageBody();

              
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
                return string.Empty;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
             //    Console.WriteLine($"Error sending email: {ex.Message}");
                return ex.Message;
            }
            finally
            {
                if (smtpClient.IsConnected)
                {
                    await smtpClient.DisconnectAsync(true);
                }
                smtpClient.Dispose();
            }
        }


        /// <summary>
        /// Use this to send email to a defined email account. Message From and To list will be ignored.
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public async Task<string> SendEmailToSystemAsync(MessageProperties messageProperties)
        {
            messageProperties.To.Clear();
            messageProperties.To.Add(_emailSettings.ToEmail);

            return await SendEmailAsync(messageProperties);
        }
    }
}
