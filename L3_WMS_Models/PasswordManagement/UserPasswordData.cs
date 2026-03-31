using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.PasswordManagement
{
    public class UserPasswordData
    {
        [Required(ErrorMessage = "Correo electronico requerido")]
        public string UserEmail { get; set; } = string.Empty;
        [Required(ErrorMessage = "Clave de acceso requerido")]
        public string Password { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
    }
}
