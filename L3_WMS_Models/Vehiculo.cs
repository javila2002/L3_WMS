using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace L3_WMS_Models
{
    public class Vehiculo : Entity
    {
        public override int? Id { get; set; } = null!;

        [Required(ErrorMessage = "Descripcion del camion requerido")]
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "VEHICULO_TRANSPORTISTA";

        [Required(ErrorMessage = "Placas requeridas")]
        public string Placas { get; set; } = string.Empty;

        public bool InfoContenerizada { get; set; } = false;

        public bool InfoCajaSeca { get; set; } = false;


        //[Required(ErrorMessage = "Tipo de camión requerido")]
        //public string TipoCamion { get; set; } = string.Empty;


        //[Required(ErrorMessage = "Marca requerida")]
        //public string Marca { get; set; } = string.Empty;

        //public string Modelo { get; set; } = string.Empty;
        //public int? Anio { get; set; }
        //public decimal? CapacidadToneladas { get; set; }
        //public string Color { get; set; } = string.Empty;
        //public string NumeroEconomico { get; set; } = string.Empty;

        [JsonIgnore]
        public int? TransportistaId { get; set; } = null!;
        [JsonIgnore]
        public Transportista? Transportista { get; set; } = null!;
    }


    


}

