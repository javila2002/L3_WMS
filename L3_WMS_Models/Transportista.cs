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

        public virtual List<Operador> Operadores { get; set; } = new List<Operador>()!;
        public virtual List<Vehiculo> Vehiculos { get; set; } = new List<Vehiculo>()!;
    }
}

   

  