using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class Espacio : Entity
    {
        public override int? Id { get; set; } = null!;

        // Formato: "R{rack},B{bahia}" por ejemplo "R1,B1"
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "ESPACIO";

        public Almacen? Almacen { get; set; }

        public int BahiaNumero { get; set; }
        public int RackNumero { get; set; }

        public EspacioEstado Estado { get; set; } = EspacioEstado.Disponible;

        public static string BuildNombre(int bahia, int rack) => $"Bahia - {bahia}, Rack - {rack}";

        #region "Definición de quien esta usando el espacio puede ser un Inventory Item o un CargoItem "
        public int? AlmacenableId { get; set; }

        public string? AlmacenableTipo { get; set; }

        [NotMapped]
        [JsonIgnore]
        public IAlmacenable? Almacenable { get; set; }
        #endregion
    }

    public enum EspacioEstado
    {
        Ocupado,
        Reservado,
        Disponible
    }
}
