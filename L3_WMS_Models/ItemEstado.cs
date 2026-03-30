using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class ItemEstado:Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override String? EnitityType { get; set; } = "ESTADO"!;

    }
}
