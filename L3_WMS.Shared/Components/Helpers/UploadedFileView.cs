using L3_WMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Graph.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Components.Helpers
{
    public class UploadedFileView: UploadedFile
    {
        // THIS PROPERTIES ARE ONLY FOR VIEW IN A MODAL CONTENT
        // DO NOT ADD TO DATABASE
        // DO NOT MOVE TO MODELS PROJECT SINCE IBROWSERFILE NEED ASP.NET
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
