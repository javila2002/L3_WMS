using System.ComponentModel.DataAnnotations;
using L3_WMS_Models;

namespace L3_WMS.Shared.Components.Helpers
{
    public class MacroVolumenForm : IValidatableObject
    {
        public string Pattern { get; set; } = "SC-###";

        public string Template
        {
            get
            {
                if (!IdentificadorDesde.HasValue || !IdentificadorHasta.HasValue)
                {
                    return string.Empty;
                }

                var desde = FormatPattern(Pattern, IdentificadorDesde.Value);
                var hasta = FormatPattern(Pattern, IdentificadorHasta.Value);

                return IdentificadorDesde == IdentificadorHasta
                    ? desde
                    : $"{desde} - {hasta}";
            }
        }

        [Required(ErrorMessage = "Embalaje es requerido.")]
        public int? EmbalajeId { get; set; }

        public Embalaje? Embalaje { get; set; }

        [Required(ErrorMessage = "Estado es requerido.")]
        public int? EstadoId { get; set; }

        public ItemEstado? Estado { get; set; }

        [Required(ErrorMessage = "Identificador Desde es requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Identificador Desde debe ser mayor a 0.")]
        public int? IdentificadorDesde { get; set; } = 1;

        [Required(ErrorMessage = "Identificador Hasta es requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Identificador Hasta debe ser mayor a 0.")]
        public int? IdentificadorHasta { get; set; } = 1;

        [Required(ErrorMessage = "Lote es requerido.")]
        public string Lote { get; set; } = string.Empty;

        [Required(ErrorMessage = "Peso es requerido.")]
        [Range(1, int.MaxValue, ErrorMessage = "Peso debe ser mayor a 0.")]
        public int? Peso { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (IdentificadorDesde.HasValue && IdentificadorHasta.HasValue && IdentificadorHasta < IdentificadorDesde)
            {
                yield return new ValidationResult(
                    "Identificador Hasta debe ser mayor o igual que Desde.",
                    new[] { nameof(IdentificadorHasta) });
            }
        }

        private static string FormatPattern(string pattern, int value)
        {
            var digits = value.ToString().PadLeft(3, '0');
            return pattern.Replace("###", digits);
        }
    }
}
