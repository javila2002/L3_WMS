using L3_WMS_Models.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{

    public class Usuario : Entity
    {

        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override String? EnitityType { get; set; } = "USUARIO"!;
        
        public override string Nombre { get; set; } = string.Empty;


        [Required(ErrorMessage = "Nombre del contacto requerido")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Correo electrónico requerido")]
        [DMSEmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(
        @"^(\+52\d{10}|\+1\d{10}|\+\d{2,3}\d{6,12})$",
        ErrorMessage = "El teléfono debe ser válido para México (+52), USA (+1) o Europa (+XX)."
        )]
        public string Telefono { get; set; } = string.Empty;

        // Subcatálogo: Área

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Area a la que pertenece el usuario requerido")]
        public int? AreaId { get; set; } = null!;
        public Area? Area { get; set; }

        // Enum: Tipo de Usuario
        public TipoUsuario TipoUsuario { get; set; } = TipoUsuario.Interno;

        public string NumeroEmpleado { get; set; } = string.Empty;

        // Subcatálogo: Rol
        [Range(1, int.MaxValue, ErrorMessage = "Rol de privilegios requerido")]
        public int RolId { get; set; }
        public Role Rol { get; set; }

        // Subcatálogo: Compañía
        [Range(1, int.MaxValue, ErrorMessage = "Compañia a la que pertenece requerido")]
        public int? CompaniaId { get; set; } = null!;
        public Compania? Compania { get; set; } 

        // Enum: Estado
        public EstadoUsuario Estado { get; set; } = EstadoUsuario.Activo;

        public DateTime Creado { get; set; }

        public string Password { get; set; } = string.Empty;

    }

    public enum TipoUsuario
    {
        Interno,
        Externo
    }

    // Enum para Estado
    public enum EstadoUsuario
    {
        Activo,
        Desactivo
    }

}

