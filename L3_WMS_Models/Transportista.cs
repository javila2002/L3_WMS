using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Transportista : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TRANSPORTISTA";

        [Required(ErrorMessage = "Nombre comercial requerido")]
        public string NombreComercial { get; set; } = string.Empty;

        [Required(ErrorMessage = "RFC requerido")]
        public string Rfc { get; set; } = string.Empty;

        public string Contacto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teléfono requerido")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "Correo requerido")]
        public string Correo { get; set; } = string.Empty;

        public string Direccion { get; set; } = string.Empty;

        public bool Activo { get; set; } = true;

        public List<Operador> Operadores { get; set; } = new();
        public List<Vehiculo> Vehiculos { get; set; } = new();
    }

    public class Operador : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "OPERADOR_TRANSPORTISTA";

        [Required(ErrorMessage = "Nombre completo requerido")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Teléfono requerido")]
        public string Telefono { get; set; } = string.Empty;

        public int TransportistaId { get; set; }
        public Transportista? Transportista { get; set; }
    }

    public class Vehiculo : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "VEHICULO_TRANSPORTISTA";

        [Required(ErrorMessage = "Tipo de camión requerido")]
        public string TipoCamion { get; set; } = string.Empty;

        [Required(ErrorMessage = "Placas requeridas")]
        public string Placas { get; set; } = string.Empty;

        [Required(ErrorMessage = "Marca requerida")]
        public string Marca { get; set; } = string.Empty;

        public string Modelo { get; set; } = string.Empty;
        public int? Anio { get; set; }
        public decimal? CapacidadToneladas { get; set; }
        public string Color { get; set; } = string.Empty;
        public string NumeroEconomico { get; set; } = string.Empty;

        public int TransportistaId { get; set; }
        public Transportista? Transportista { get; set; }
    }
}