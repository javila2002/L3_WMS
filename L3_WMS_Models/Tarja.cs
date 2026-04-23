using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Tarja : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TARJA";

        public DateTime Creada { get; set; } = DateTime.Now;

        public TipoOperacionTarja TipoOperacion { get; set; } = TipoOperacionTarja.Recepcion;

        public Transportista Transportista { get; set; }

        public DateTime FechaHoraInicio { get; set; }
        public DateTime FechaHoraTermino { get; set; }

        public Producto Producto { get; set; }
        public Clasificacion Clasificacion { get; set; }

        public List<Contenido> Contenido { get; set; } = new();

        public string Sello { get; set; } = string.Empty;

        public string Observaciones { get; set; } = string.Empty;

        //Documents Navigator
        public List<UploadedFile> Documentos { get; set; } = new List<UploadedFile>();

    }

    public enum TipoOperacionTarja
    {
        Entrega,
        Recepcion,
        Exportacion
    }
}