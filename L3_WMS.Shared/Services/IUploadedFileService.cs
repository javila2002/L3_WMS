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
    public interface IUploadedFileService: IServiceable<UploadedFile>
    {
        public Task<OperationResult> ChangeUploadedFileStatus(int id, UploadedFile newFileStatus);
        public Task<OperationResult> UploadFileToOnPrem(IBrowserFile file, int tarjaID);
    }
}
