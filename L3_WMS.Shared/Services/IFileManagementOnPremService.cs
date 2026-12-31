using L3_WMS_Models;
using L3_WMS_Models.Helper;
using Microsoft.JSInterop;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Services
{
    public interface IFileManagementOnPremService: IServiceable<UploadedFile>
    {
        public Task<List<UploadedFile>> GetAllFilesByTarja(int tarjaId);
        public Task<OperationResultValue<UploadedFile>> UploadFile(MemoryStream file, string fileName, int tarjaId, string descripcion = "");
        public Task<OperationResult> ConfirmFileSave(int fileId);
        public Task<OperationResult> DeleteFileFromServer(int fileId);
        public Task<DotNetStreamReference> DownloadFile(int fileId);
    }
}
