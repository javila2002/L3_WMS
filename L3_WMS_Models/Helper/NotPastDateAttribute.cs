using System;
using System.ComponentModel.DataAnnotations;

namespace L3_WMS_Models.Helper
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public sealed class NotPastDateAttribute : ValidationAttribute
    {
        public NotPastDateAttribute()
        {
            ErrorMessage = "La fecha de ingreso debe ser mayor o igual a hoy.";
        }

        public override bool IsValid(object? value)
        {
            if (value is null)
            {
                return false;
            }

            if (value is DateTime dateTime)
            {
                return dateTime.Date >= DateTime.Today;
            }

            return false;
        }
    }
}