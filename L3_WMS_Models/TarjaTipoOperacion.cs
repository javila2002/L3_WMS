using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class TarjaTipoOperacion : Entity
    {
        public override int? Id { get; set; } = null!;

        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TARJA_TIPO_OPERACION";

        public TipoOperacionTarja TipoOperacion { get; set; } = TipoOperacionTarja.Entrada;

        public int Consecutivo { get; set; } = 0;

        public string Nomenclatura { get; set; } = string.Empty;

        public static string FormatFolio(string? nomenclatura, int consecutivo)
            => string.IsNullOrWhiteSpace(nomenclatura)
                ? consecutivo.ToString("0000")
                : $"{nomenclatura.Trim().ToUpperInvariant()}-{consecutivo:0000}";


    }

    public enum TipoOperacionTarja
    {

        Entrada,
        Salida
    }
}