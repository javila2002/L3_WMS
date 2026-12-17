using L3_WMS_Models.WorkFlowManagement;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Runtime.CompilerServices;

namespace L3_WMS_Models
{
    public class Tarja : Entity, IWorkFlowable<TarjaEstados>
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TARJA";
        public DateTime Creada { get; set; } = DateTime.Now;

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


        public virtual List<Embarque> Embarques { get; set; } = default!;

        public string Sello { get; set; } = string.Empty;

        public int CantidadBultos { get; set; }


        public float PesoTotal { get; set; }

        public string OrdenCompra { get; set; } = string.Empty;

        public string Contenedor { get; set; } = string.Empty;

        // Documents Navigator
        public List<UploadedFile> Documentos { get; set; } = new List<UploadedFile>();

        // Comments Navigator
        public List<TarjaComments> Comentarios { get; set; } = new List<TarjaComments>();

        #region IFLowable Implementation
        public TarjaEstados Status { get; set; } = TarjaEstados.Inicializando;

        private static readonly List<Stage<TarjaEstados>> StagesDefinition =
        [
            new Stage<TarjaEstados> { Id = 1, Descripcion = "Capturada", Status = TarjaEstados.Capturada, StageType = StageType.Incio },
            new Stage<TarjaEstados> { Id = 2, Descripcion = "Validaci�n", Status = TarjaEstados.Validacion, StageType = StageType.Fase },
            new Stage<TarjaEstados> { Id = 3, Descripcion = "Aplicada", Status = TarjaEstados.Aplicada, StageType = StageType.Fase },
            new Stage<TarjaEstados> { Id = 4, Descripcion = "Detenido", Status = TarjaEstados.Detenido, StageType = StageType.Fase },
            new Stage<TarjaEstados> { Id = 5, Descripcion = "Verificada", Status = TarjaEstados.Verificada, StageType = StageType.Fase },
            new Stage<TarjaEstados> { Id = 6, Descripcion = "Revaluada", Status = TarjaEstados.Revaluada, StageType = StageType.Fase },
            new Stage<TarjaEstados> { Id = 7, Descripcion = "Cancelada", Status = TarjaEstados.Cancelada, StageType = StageType.Final },
            new Stage<TarjaEstados> { Id = 8, Descripcion = "Inspeccion", Status = TarjaEstados.Inspeccion, StageType = StageType.Fase },
            new Stage<TarjaEstados> { Id = 9, Descripcion = "Inicializada", Status = TarjaEstados.Inicializando, StageType = StageType.Fase },
            new Stage<TarjaEstados> { Id = 10, Descripcion = "Inválida", Status = TarjaEstados.Invalida, StageType = StageType.Fase }
        ];

        [NotMapped]
        public List<Stage<TarjaEstados>> Stages
        {
            get => StagesDefinition;
            set { }
        }

        public List<StageAudit<TarjaEstados>> StageAudits { get; set; } = new();

        public event EventHandler<StageChangedEventArgs<TarjaEstados>>? StageChanged;

        public void SetStage(Stage<TarjaEstados> stage)
        {
            Status = stage.Status;

            var audit = new StageAudit<TarjaEstados>
            {
                EnitityKey = Id ?? 0,
                EntityName = EnitityType!,
                TimeStamp = DateTime.UtcNow,
                Stage = stage
            };

            StageAudits.Add(audit);

            StageChanged?.Invoke(this, new StageChangedEventArgs<TarjaEstados>(stage, Status, audit));
        }
        #endregion

       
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
        Invalida
    }
}
