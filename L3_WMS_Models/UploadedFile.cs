using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class UploadedFile: Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;
        [NotMapped]
        public override string? EnitityType { get; set; } = "UPLOADEDFILE";
        public UploadedFileStatus FileStatus { get; set; } = UploadedFileStatus.OnPremises;

        //Navigator
        public int TarjaId { get; set; }
        public Tarja? Tarja { get; set; } = null;
    }
    public enum UploadedFileStatus
    {
        OnPremises,
        OnCloud,
        Deleted
    }
}
