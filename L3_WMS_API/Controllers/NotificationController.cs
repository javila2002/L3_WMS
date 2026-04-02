using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using L3_WMS_Models;
using L3_WMS_Models.Config;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client.Platforms.Features.DesktopOs.Kerberos;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly FirebaseSettings _fbSettings;

        public NotificationController(IOptions<FirebaseSettings> options)
        {
            _fbSettings = options.Value;
            
            FirebaseApp.Create(
                new AppOptions()
                {
                    Credential = CredentialFactory.FromFile<ServiceAccountCredential>(_fbSettings.PrivateKeyFilePath).ToGoogleCredential(),
                    ProjectId = _fbSettings.ProjectId
                }
            );
        }

        // Functions:
        // POST - SendNotificationToUser: request a notification to be sent to a specific user
        // POST - SessionLogin: registers a device token related to a user ID (removes any other register with that token)
        // DELETE - SessionLogout: deletes a register with the defined device token


        //POST: api/Notification
        [HttpPost]
        public async Task<ActionResult<Role>> SendNotification(NotificationData notification)
        {
            //TODO: ESTO DEBE SER UNA CONSULTA A LA BASE DE DATOS POR USUARIO
            var registrationToken = "eqgHJJLB4-on0zE7VsvF9q:APA91bFHhRic4N7fERHs0wAAN0YY7JM14oKSznYgZOMYybLZeSHVImmFpQfGm9fsFB7YS0aKtqB1qyCKekJcGqprnH5O3iRnBlKdmVSRt7oRoL6F8ZGj-CQ";
            var message = new Message()
            {
                Notification = new()
                {
                    Title = "Server N. Title",
                    Body = notification.Message
                },
                Token = registrationToken,
            };
            string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
            Console.WriteLine("Successfully sent message: " + response);
            if (string.IsNullOrWhiteSpace(response))
            {
                return StatusCode(500, $"Firebase response was empty.");
            }
            return Ok();
        }

    }

    public class NotificationData
    {
        public string Message { get; set; } = string.Empty;
    }
}
