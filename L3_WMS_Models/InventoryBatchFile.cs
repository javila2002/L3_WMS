using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class InventoryBatchFile : Entity
    {
        public override int? Id { get; set; }

        public override string Nombre { get; set; } = string.Empty;

        public override string? EnitityType { get; set; }
            = nameof(InventoryBatchFile);

        public string NombreArchivo { get; set; } = string.Empty;

        public string RutaArchivo { get; set; } = string.Empty;

        public string Folio { get; set; } = string.Empty;

        public string? Observaciones { get; set; }

        public DateTime UploadedDate { get; set; }

        public InventoryBatchStatus Estatus { get; set; }
    }

    public enum InventoryBatchStatus
    {
        Uploaded = 1,
        Processed = 2
    }
}
