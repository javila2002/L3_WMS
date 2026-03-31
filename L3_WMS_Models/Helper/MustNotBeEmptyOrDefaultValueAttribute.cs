using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Helper
{
    public class MustNotBeEmptyOrDefaultValueAttribute : ValidationAttribute
    {
        private readonly string _defaultValue;

        public MustNotBeEmptyOrDefaultValueAttribute(string defaultValue)
        {
            _defaultValue = defaultValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null && value.ToString() != _defaultValue)
            {
                return ValidationResult.Success!;
            }

            return new ValidationResult(ErrorMessage ?? $"Se requiere seleccionar una compañia.", new[] { validationContext.MemberName! });
        }
    }
}
