using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Notifications
{
    public class NotificationTokenSession
    {
        [Key]
        public int? Id { get; set; } = null!;
        public string RegisterToken { get; set; } = string.Empty;
        public DateTime TokenExpiry { get; set; } = DateTime.Now;

        //User relation and Navigator - Unidirectional
        public int UserId { get; set; } 
        public Usuario? User { get; set; } = null;
    }
}
