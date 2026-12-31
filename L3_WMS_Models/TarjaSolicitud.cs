using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class TarjaSolicitud : Entity
    {
        public override int? Id { get; set; } = null!;

        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TARJA_SOLICITUD";

        [Required(ErrorMessage = "Escribe una descripcion de la solicitud")]
        public string Descripcion { get; set; } = string.Empty;

        public DateTime Creada { get; set; } = DateTime.Now;

        public int? CreadaPorId { get; set; }
        public Usuario? CreadaPor { get; set; }

        [Required(ErrorMessage = "Selecciona la clasificacion")]
        public int ClasificacionId { get; set; }
        public Clasificacion? Clasificacion { get; set; }

        [Required(ErrorMessage = "Selecciona el producto")]
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }

        [Required(ErrorMessage = "Selecciona el cliente dueño de la carga")]
        public int CompaniaId { get; set; }
        public Compania? Compania { get; set; }

        public string TipoTransporte { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecciona el transporte")]
        public int VehiculoId { get; set; }
        public Vehiculo? Vehiculo { get; set; }

        public DateTime FechaHoraInicio { get; set; } = DateTime.Now;
        public DateTime FechaHoraTermino { get; set; } = DateTime.Now;

        public TarjaSolicitudEstados Status { get; set; } = TarjaSolicitudEstados.Inicializada;

        public int? TarjaId { get; set; }
        public Tarja? Tarja { get; set; }

        public string NumeroTarja { get; set; } = string.Empty;

        public List<TarjaSolicitudEmbarque> Embarques { get; set; } = new();
    }

    public class TarjaSolicitudEmbarque : Entity
    {
        public override int? Id { get; set; } = null!;

        [Required(ErrorMessage = "No de Embarque requerido")]
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TARJA_SOLICITUD_EMBARQUE";

        public string Lotes { get; set; } = string.Empty;

        public int TarjaSolicitudId { get; set; }

        [JsonIgnore]
        public TarjaSolicitud? TarjaSolicitud { get; set; }
    }

    public enum TarjaSolicitudEstados
    {
        Inicializada,
        Enviada,
        Generando,
        Atendida
    }
}
