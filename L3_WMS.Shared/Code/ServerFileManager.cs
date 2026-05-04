using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Components.Forms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Code
{
    [Obsolete("All file operatios must be moved to API project")]
    public class ServerFileManager
    {
        private const string mainFolderName = "Uploads";

        public Stream? GetFileAsStream(string fileName, string reference)
        {
            var path = GetFolderPath(reference);
            var filePath = Path.Combine(path, fileName);

            if (File.Exists(filePath))
            {
                return File.OpenRead(filePath);
            }
            return null;
        }

        public async Task<OperationResult> UploadFile(IBrowserFile file, string reference)
        {
            OperationResult result = new();

            try
            {
                string folderPath = EnsureFolder(reference);
                await using var stream = file.OpenReadStream(maxAllowedSize: 1024 * 1024 * 10); // 10MB limit
                await using var fs = new FileStream(folderPath, FileMode.Create);
                await stream.CopyToAsync(fs);
            }
            catch (Exception e)
            {
                result.ExceptionMessage = e.Message;
                return result;
            }

            result.IsSuccess = true;
            return result;
        }

        public OperationResult DeleteFile(string fileName, string reference)
        {
            OperationResult result = new();
            try
            {
                string folderPath = GetFolderPath(reference);
                string filePath = Path.Combine(folderPath, fileName);
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception e)
            {
                result.ExceptionMessage = e.Message;
                return result;
            }

            result.IsSuccess = true;
            return result;

        }


        private string EnsureFolder(string reference)
        {
            string targetFolder = GetFolderPath(reference);
            Directory.CreateDirectory(targetFolder);
            return targetFolder;
        }

        private string GetFolderPath(string reference)
        {
            string wwwrootPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
            string targetFolder = Path.Combine(wwwrootPath, mainFolderName, reference);
            return targetFolder;
        }
    }
}
