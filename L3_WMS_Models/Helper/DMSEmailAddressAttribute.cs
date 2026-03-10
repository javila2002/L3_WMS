using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Helper
{
    public class DMSEmailAddressAttribute : ValidationAttribute
    {
        public DMSEmailAddressAttribute()
        {
            ErrorMessage = "Formato de la direccion de correo invalido";
        }

        public override bool IsValid(object? value)
        {
            if (value == null || (string)value == string.Empty!)
            {
                return true; // Consider null as valid, use [Required] for mandatory fields
            }
            var email = value as string;
            if (email != null)
            {
                // Simple regex for email validation
                var emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return System.Text.RegularExpressions.Regex.IsMatch(email, emailPattern);
            }
            return false;
        }
    }
}
