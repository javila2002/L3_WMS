using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class CargoItem : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "CARGO_ITEM";

        public Identificador? Identificador { get; set; }


        public int? EstadoId { get; set; } = null!;
        public ItemEstado? Estado { get; set; }


        [JsonIgnore]
        public int EmbarqueId { get; set; }
        [JsonIgnore]
        public Embarque Embarque { get; set; } = default!;


    }

}