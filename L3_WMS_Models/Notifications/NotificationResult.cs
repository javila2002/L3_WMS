using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Notifications
{
    public class NotificationResult
    {
        public int UserId { get; set; } = -1;
        public bool IsSuccess { get; set; } = false;
        public string ExceptionMessage { get; set; } = string.Empty;
    }
}
