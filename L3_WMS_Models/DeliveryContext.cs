using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class DeliveryContext : Entity
    {
        public override int? Id { get; set; } = null!;

        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "DELIVERY_CONTEXT";



        public int EmbarqueId { get; set; }
        public Embarque? Embarque { get; set; }


        public int? TarjaId { get; set; }
        [JsonIgnore]
        public Tarja? Tarja { get; set; }

        public List<DeliveryContextLote> LoteList { get; set; } = new();


    }
}
