using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;

namespace L3_WMS_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FirebaseController : ControllerBase
    {
        [HttpPost]
        public async Task<ActionResult<Role>> SendNotification(NotificationData notification)
        {
            FirebaseApp.Create(
                new AppOptions()
                {
                    //Credential = GoogleCredential.FromFile("/Access/Firebase_PrivateKey.json")
                    Credential = CredentialFactory.FromFile("/Access/Firebase_PrivateKey.json",JsonCredentialParameters.ServiceAccountCredentialType)
                }
            );

            return Ok();
        }
    }

    public class NotificationData
    {
        public string Message = string.Empty;
    }
}
