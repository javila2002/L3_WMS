using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    using System;

    
        public class Usuario
        {
            public int? Id { get; set; }= null!;
            public string NombreCompleto { get; set; } = string.Empty;            
            public string Email { get; set; } = string.Empty;
            public string Telefono { get; set; } = string.Empty;

            // Subcatálogo: Área
            public Area? Area { get; set; } = null!;

            // Enum: Tipo de Usuario
            public TipoUsuario TipoUsuario { get; set; } = TipoUsuario.Interno;

            public string NumeroEmpleado { get; set; } = string.Empty;

            // Subcatálogo: Rol
            public Rol? Rol { get; set; } = null!;

            // Subcatálogo: Compañía
            public Compania? Compania { get; set; } = null!;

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

