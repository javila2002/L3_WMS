using L3_WMS_Models;
using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Services
{
    public interface IFileManagementService: IServiceable<UploadedFile>
    {
        public Task<List<UploadedFile>> GetAllFilesByTarja(int tarjaId);
        public Task<OperationResultValue<UploadedFile>> UploadFileToOnPrem(MemoryStream file, string fileName, int tarjaId);
        public Task<OperationResult> MoveFileFromOnPremToCloud(int fileId);
        public Task<OperationResult> DeleteFileFromServer(int fileId);
        public Task<string> GenerateSASURL(int fileId);
    }
}
