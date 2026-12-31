using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using L3_WMS_API.DBContext;
using L3_WMS_Models;
using L3_WMS_Models.Config;
using L3_WMS_Models.Notifications;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Data;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController : ControllerBase
    {
        private readonly L3_WMSDBContext _context;
        private readonly FirebaseSettings _fbSettings;

        public NotificationController(L3_WMSDBContext context, IOptions<FirebaseSettings> options)
        {
            _context = context;
            _fbSettings = options.Value;

            if (FirebaseApp.DefaultInstance == null)
            {
                FirebaseApp.Create(
                    new AppOptions()
                    {
                        Credential = CredentialFactory.FromFile<ServiceAccountCredential>(_fbSettings.PrivateKeyFilePath).ToGoogleCredential(),
                        ProjectId = _fbSettings.ProjectId
                    }
                );
            }
        }

        // Functions:
        // POST - SendNotificationToUser: request a notification to be sent to a specific user
        // POST - SessionLogin: registers a device token related to a user ID (removes any other register with that token)
        // DELETE - SessionLogout: deletes a register with the defined device token
        [HttpPost("Session/Login")]
        public async Task<ActionResult> SessionLogin(NotificationTokenData tokenData)
        {
            Usuario? user = await _context.Usuarios.FindAsync(tokenData.UserId);
            if (user == null)
            {
                return BadRequest("No se encontró el usuario.");
            }

            NotificationTokenSession? session = await _context.NotificationTokenSessions.FindAsync(tokenData.RegisterToken);
            if (session == null)
            {
                // no session exists with the token, set a new one
                session = new()
                {
                    RegisterToken = tokenData.RegisterToken,
                    TokenExpiry = DateTime.UtcNow.AddDays(30),
                    UserId = tokenData.UserId
                };
                _context.NotificationTokenSessions.Add(session);
                await _context.SaveChangesAsync();
            }
            else
            {
                // a session exists using this token, new user takes place
                session.UserId = tokenData.UserId;
                session.TokenExpiry = DateTime.UtcNow.AddDays(30);
                _context.Entry(session).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }

            return Ok();
        }

        [HttpPost("Session/Logout")]
        public async Task<ActionResult> SessionLogout(NotificationTokenData tokenData)
        {
            NotificationTokenSession? session = await _context.NotificationTokenSessions.FindAsync(tokenData.RegisterToken);
            if (session == null)
            {
                return BadRequest("No se encontró sesión con ese token.");
            }

            if (session.UserId == tokenData.UserId)
            {
                // token existe y el usuario es correcto, borra la sesión
                _context.NotificationTokenSessions.Remove(session);
                await _context.SaveChangesAsync();
            }
            else
            {
                return BadRequest("Datos no coinciden");
            }
            
            return Ok();
        }

        //POST: api/Notification
        [HttpPost]
        public async Task<ActionResult<List<NotificationResult>>> SendNotification(NotificationProperties notification)
        {
            List<NotificationResult> results = new();
            List<Usuario> targets = new();

            if (notification.UserId == null && string.IsNullOrWhiteSpace(notification.ToRole))
            {
                return BadRequest("No se definió un usuario o rol");
            }

            if (notification.UserId != null)
            {
                Usuario? user = await _context.Usuarios.FindAsync(notification.UserId);
                if (user == null)
                {
                    return BadRequest("No se encontró el usuario.");
                }
                targets.Add(user);
            }
            else
            {
                targets.AddRange(await GetUsersByRoleAsync(notification.ToRole));
            }

            if (targets.Count == 0)
            {
                return BadRequest("No se encontró el usuario requerido");
            }

            foreach (var target in targets)
            {
                results.AddRange(await SendNotificationForUser(target, notification));
            }

            return results;
        }

        //Common functions
        private async Task<List<Usuario>> GetUsersByRoleAsync(string roleName)
        {
            List<Usuario> users = await _context.Usuarios.Where(u => u.Rol.Nombre == roleName).ToListAsync();
            return users;
        }

        private async Task<List<NotificationResult>> SendNotificationForUser(Usuario user, NotificationProperties notification)
        {
            List<NotificationResult> results = new();
            var registrationTokens = _context.NotificationTokenSessions.Where(n => n.UserId == user.Id).ToList();
            List<Message> messages = new();
            foreach (var token in registrationTokens) 
            {
                var message = new Message()
                {
                    Notification = new()
                    {
                        Title = notification.Title,
                        Body = notification.Message
                    }
                };
                message.Token = token.RegisterToken;
                messages.Add(message);
            }

            if (messages.Count == 0)
            {
                return results;//we return an empty result
            }

            var response = await FirebaseMessaging.DefaultInstance.SendEachAsync(messages);

            for (int i = 0; i<messages.Count; i++)
            {
                NotificationResult result = new();
                result.UserId = user.Id ?? -1;
                result.IsSuccess = response.Responses[i].IsSuccess;
                if (!result.IsSuccess)
                {
                    result.ExceptionMessage = response.Responses[i].Exception.Message;
                    await RemoveOldToken(messages[i].Token);
                }
                results.Add(result);
            }
            return results;
        }

        private async Task RemoveOldToken(string token)
        {
            NotificationTokenSession? session = await _context.NotificationTokenSessions.FindAsync(token);
            if (session != null)
            {
                _context.NotificationTokenSessions.Remove(session);
                await _context.SaveChangesAsync();
            }
        }
    }
}
