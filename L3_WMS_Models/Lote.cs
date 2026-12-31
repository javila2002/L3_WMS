using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class Lote : Entity
    {
        public override int? Id { get; set; } = null!;

        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "LOTE";

        public int? EmbarqueId { get; set; }
        [JsonIgnore]
        public Embarque? Embarque { get; set; }

        public List<CargoItem> CargoItems { get; set; } = new();

        [JsonIgnore]
        public List<InventarioItem> InventarioItems { get; set; } = new();
    }
}
