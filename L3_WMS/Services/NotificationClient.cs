using L3_WMS.Shared.Services;
using Plugin.Firebase.CloudMessaging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Services
{
    public class NotificationClient : INotificationClient
    {
        public async Task<string> GetDeviceToken()
        {
            await CrossFirebaseCloudMessaging.Current.CheckIfValidAsync();
            var token = await CrossFirebaseCloudMessaging.Current.GetTokenAsync();

            return token;
        }
    }
}
