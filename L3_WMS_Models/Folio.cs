using System.ComponentModel.DataAnnotations.Schema;


namespace L3_WMS_Models
{
    public class Folio : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "FOLIO";

        public int Consecutivo { get; set; } = 0;

        public string Nomenclatura { get; set; } = string.Empty;
    }
}
