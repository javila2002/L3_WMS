using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Notifications
{
    public class NotificationProperties
    {
        public int? UserId { get; set; } = null;
        public string ToRole { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}
