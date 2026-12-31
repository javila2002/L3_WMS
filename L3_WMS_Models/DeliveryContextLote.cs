using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class DeliveryContextLote : Entity
    {
        public override int? Id { get; set; } = null!;

        public override string Nombre { get; set; } = string.Empty;


        [NotMapped]
        public override string? EnitityType { get; set; } = "DELIVERY_CONTEXTLOTE";

        public int? LoteId { get; set; }
        public Lote? Lote { get; set; }

        public List<DeliveryContextInventarioItem> DeliveryContextInventarioItems { get; set; } = new();

        [NotMapped]
        public List<int> InventarioItemIds { get; set; } = new();

        public int? DeliveryContextId { get; set; }
        [JsonIgnore]
        public DeliveryContext? DeliveryContext { get; set; }




    }
}
