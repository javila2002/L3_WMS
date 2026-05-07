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

        // Foreign Key
        public int TarjaId { get; set; }
        //Navigator
        public Tarja? Tarja { get; set; } = null;
    }

    public enum UploadedFileStatus
    {
        OnPremises,
        OnCloud,
        Deleted
    }

    public class UploadedFileView : UploadedFile
    {
        // THIS PROPERTIES ARE ONLY FOR VIEW IN A MODAL CONTENT
        // DO NOT ADD TO DATABASE
        public bool SavedOnDB = false;
        public string FileLink = string.Empty;
        public MemoryStream? File = null;

        public UploadedFile GetUploadedFile()
        {
            return new UploadedFile
            {
                Id = this.Id,
                Nombre = this.Nombre,
                EnitityType = this.EnitityType,
                FileStatus = this.FileStatus,
                TarjaId = this.TarjaId,
            };
        }

        public void CopyFrom(UploadedFile properties)
        {
            Id = properties.Id;
            Nombre = properties.Nombre;
            EnitityType = properties.EnitityType;
            FileStatus = properties.FileStatus;
            TarjaId = properties.TarjaId;

        }
    }
}
