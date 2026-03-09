namespace L3_WMS_Models
{

    public class Usuario : Entity
    {
        public override int? Id { get; set; } = null!;
        public string NombreCompleto { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;

        // Subcatálogo: Área
        public Area? Area { get; set; } = new()!;

        // Enum: Tipo de Usuario
        public TipoUsuario TipoUsuario { get; set; } = TipoUsuario.Interno;

        public string NumeroEmpleado { get; set; } = string.Empty;

        // Subcatálogo: Rol
        public Role Rol { get; set; } = new()!;

        // Subcatálogo: Compañía
        public Compania? Compania { get; set; } = new()!;

        // Enum: Estado
        public EstadoUsuario Estado { get; set; } = EstadoUsuario.Activo;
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

