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

        public int? EstadoId { get; set; }
        public ItemEstado? Estado { get; set; }
        public Localizacion? Localizacion { get; set; }
        public Identificador? Identificador { get; set; }


        [JsonIgnore]
        public int EmbarqueId { get; set; }
        [JsonIgnore]
        public Embarque? Embarque { get; set; }



    }

}