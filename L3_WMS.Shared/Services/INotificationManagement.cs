using L3_WMS_Models.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Services
{
    public interface INotificationManagement
    {
        public Task SendNotificationToUserAsync(NotificationProperties notification);
        public Task NotificationSessionStartAsync(NotificationTokenData tokenData);
        public Task NotificationSessionStopAsync(NotificationTokenData tokenData);
    }
}
