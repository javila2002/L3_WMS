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
    }

    public enum TipoOperacionTarja
    {
        Entrada,
        Salida
    }
}