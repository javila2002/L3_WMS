using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Volumen : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "VOLUMEN";

        public Identificador? Identificador { get; set; }
        public Localizacion? Localizacion { get; set; }
    }
}