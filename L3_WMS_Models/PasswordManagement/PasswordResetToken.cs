using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.PasswordManagement
{
    public class PasswordResetToken
    {
        [Key]
        public int? Id { get; set; } = null!;
        public string UserEmail { get; set; } = string.Empty;

        [MaxLength(64)] //we are using 64 character hexadecimal string
        public string Token { get; set; } = string.Empty;
        public DateTime TokenExpiry { get; set; } = DateTime.Now;
    }
}
