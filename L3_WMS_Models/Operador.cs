using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace L3_WMS_Models
{
    public class Operador : Entity
    {
        public override int? Id { get; set; } = null!;
[NotMapped]
        public override string? EnitityType { get; set; } = "OPERADOR_TRANSPORTISTA";

        [Required(ErrorMessage = "Nombre completo requerido")]
        public string NombreCompleto { get; set; } = string.Empty;
        [Required(ErrorMessage = "Nombre de contacto requerido")]
        public override string Nombre { get; set; } = string.Empty;



        [Required(ErrorMessage = "Teléfono requerido")]
        public string Telefono { get; set; } = string.Empty;



        [JsonIgnore]
        public int? TransportistaId { get; set; } = null!;

        [JsonIgnore]
        public Transportista? Transportista { get; set; } = null!;
    }
}
