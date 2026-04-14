using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Notifications
{
    // This is used for API requests
    public class NotificationTokenData
    {
        public string RegisterToken { get; set; } = string.Empty;
        public int UserId { get; set; }
    }
}
