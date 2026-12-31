using L3_WMS_Models.WorkFlowManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;

namespace L3_WMS_Models
{
    public class Tarja : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TARJA";
        public DateTime Creada { get; set; } = DateTime.Now;

        public TarjaEstados Status { get; set; } = TarjaEstados.Inicializando;

        public int? CreadaPorId { get; set; }
        public Usuario? CreadaPor { get; set; }

        [Required(ErrorMessage = "Selecciona un tipo de operacion")]
        public int TarjaTipoOperacionId { get; set; }
        public TarjaTipoOperacion TarjaTipoOperacion { get; set; } = null!;

        [Required(ErrorMessage = "Selecciona el Transportista")]
        public int TransportistaId { get; set; }
        public Transportista? Transportista { get; set; }
        


        [Required(ErrorMessage = "Selecciona el Transportista")]
        public int OperadorId { get; set; }
        public Operador? Operador { get; set; }


        [Required(ErrorMessage = "Selecciona el Vehiculo asignado ")]
        public int VehiculoId { get; set; }
        public Vehiculo? Vehiculo { get; set; }



        [Required(ErrorMessage = "Asigna la fecha de inicio")]
        public DateTime FechaHoraInicio { get; set; } = DateTime.Now;
        public DateTime FechaHoraTermino { get; set; }


        [Required(ErrorMessage = "Selecciona el Producto asociado a la Tarja")]
        public int ProductoId { get; set; }
        public Producto? Producto { get; set; }


        [Required(ErrorMessage = "Selecciona la Clasificaci�n asociado a la Tarja")]
        public int ClasificacionId { get; set; }
        public Clasificacion? Clasificacion { get; set; }

        [Required(ErrorMessage = "Selecciona el cliente due�o del producto")]
        public int? CompaniaId { get; set; }
        public Compania? Compania { get; set; }


        public virtual List<Embarque>? Embarques { get; set; } = null;

        public string Sello { get; set; } = string.Empty;

        public int CantidadBultos { get; set; }


        public float PesoTotal { get; set; }

        public string OrdenCompra { get; set; } = string.Empty;

        public string Contenedor { get; set; } = string.Empty;

        // Documents Navigator
        public List<UploadedFile> Documentos { get; set; } = new List<UploadedFile>();

        // Comments Navigator
        public List<TarjaComments> Comentarios { get; set; } = new List<TarjaComments>();

        public List<DeliveryContext> Deliverables { get; set; } = new List<DeliveryContext>();




    }

    public enum TarjaEstados
    {
        Inicializando,
        Capturada,
        Validacion,
        Aplicada,
        Detenido,
        Verificada,
        Revaluada,
        Cancelada,
        Inspeccion,
        Invalida,
        Liberada,
        Requerido
    }
}
