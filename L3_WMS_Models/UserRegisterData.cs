using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L3_WMS_Models.Helper;

namespace L3_WMS_Models
{
    public class UserRegisterData
    {
        [Required(ErrorMessage = "Se requiere el nombre completo")]
        public string? UserFullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere su e-mail")]
        public string? Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Se requiere su teléfono de contacto")]
        public string? Phone { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Se require el nombre de su compañia")]
        [MustNotBeEmptyOrDefaultValue("NoValidCompanyName")]
        public string? Company { get; set; }
    }
}
