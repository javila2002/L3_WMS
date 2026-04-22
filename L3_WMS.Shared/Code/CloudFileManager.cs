using Azure.Identity;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Azure.Storage.Sas;
using L3_WMS_Models.Config;
using L3_WMS_Models.Helper;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.IO.Enumeration;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Code
{
    public class CloudFileManager
    {
        private FileShareSettings _azureSettings;

        public CloudFileManager(IOptions<FileShareSettings> azureSettings) 
        {
            _azureSettings = azureSettings.Value;
            
        }

        //Functions needed
        // Erase a folder
        // Erase a file


        public string GetFileSASURL(string reference, string filename)
        {
            string filePath = $"{_azureSettings.DocumentsRootPath}/{reference}/{filename}";

            ShareFileClient fileClient = new ShareFileClient(
                _azureSettings.StorageAccountConnectionString,
                _azureSettings.ShareName,
                filePath);

            // 2. Define SAS constraints
            ShareSasBuilder sasBuilder = new ShareSasBuilder()
            {
                ShareName = _azureSettings.ShareName,
                FilePath = filePath,
                Resource = "f", // "f" for file, "s" for share
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1) // Token valid for 1 hour
            };

            sasBuilder.SetPermissions(ShareFileSasPermissions.Read); //user can ONLY read the file for download

            // 3. Generate direct URL
            Uri directSasUrl = fileClient.GenerateSasUri(sasBuilder);
            string userDownloadUrl = directSasUrl.ToString();
            return userDownloadUrl;
        }

        //public async Task<byte[]> DownloadFileAsByteArray(string filePath, string fileName)
        //{
        //    // Initialize the ShareClient
        //    ShareClient share = new ShareClient(_azureSettings.StorageAccountConnectionString, _azureSettings.ShareName);

        //    // Get a reference to the root directory and then the file
        //    ShareDirectoryClient directory = share.GetDirectoryClient(_azureSettings.DocumentsRootPath);
        //    ShareFileClient file = directory.GetFileClient("TestFile.txt");

        //    // Download the file to the specified local path
        //    ShareFileDownloadInfo download = await file.DownloadAsync();
        //    using (MemoryStream stream = new())
        //    {
        //        await download.Content.CopyToAsync(stream);
        //        return stream.ToArray();
        //    }
        //}

        public async Task<OperationResult> RemoveFile(string reference, string fileName)
        {
            OperationResult result = new();
            ShareDirectoryClient directoryClient = GetBaseDirectoryClient(reference);
            var file = directoryClient.GetFileClient(fileName);
            try
            {
                await file.DeleteIfExistsAsync();
            }
            catch(Exception e)
            {
                result.ExceptionMessage = e.Message;
            }
            result.IsSuccess = true;
            return result;
        }

        public async Task<OperationResult> RemoveFolderPath(string reference, bool removeContent = false)
        {
            OperationResult result = new();
            ShareDirectoryClient directoryClient = GetBaseDirectoryClient(reference);
            var folderItems = directoryClient.GetFilesAndDirectoriesAsync();
            await foreach (var item in folderItems)
            {
                if (!item.IsDirectory)//if it's a file
                {
                    if (removeContent)
                    {
                        // NOTE:THIS PROCESS DOES NOT SUPPORT NESTED FOLDERS
                        await directoryClient.GetFileClient(item.Name).DeleteAsync();
                    }
                    else
                    {
                        result.ExceptionMessage = "El directorio aún tiene archivos. Borre los archivos antes de borrar el directorio.";
                        return result;
                    }
                }
            }

            await directoryClient.DeleteAsync();

            result.IsSuccess = true;
            return result;
        }

        public async Task<OperationResult> UploadFile(IBrowserFile browserFile, string reference)
        {
            OperationResult result = new();
            ShareDirectoryClient directoryClient = await EnsurePath(reference);

            //we sanitize file name because it depends completely from the user
            string fileName = SanitizeFileName(browserFile.Name);
            ShareFileClient file = directoryClient.GetFileClient(fileName);

            if (await file.ExistsAsync())
            {
                result.ExceptionMessage = "Ya existe un archivo con ese nombre. Borre el viejo archivo o cambie el nombre del nuevo archivo.";
                return result;
            }

            try
            {
                // DEFINIR QUE TANTO LE DAMOS DE PERMITIDO EL TAMAÑO DE LOS ARCHIVOS
                using (Stream stream = browserFile.OpenReadStream(1024 * 1024 * 10))
                {
                    await file.CreateAsync(stream.Length);
                    await file.UploadAsync(stream);
                }
            }
            catch (Exception ex)
            {
                result.ExceptionMessage = ex.Message;
                return result;
            }
            result.IsSuccess = true;
            return result;
        }

        private ShareDirectoryClient GetBaseDirectoryClient(string reference)
        {
            ShareClient shareClient = new ShareClient(_azureSettings.StorageAccountConnectionString, _azureSettings.ShareName);
            string path = $"{_azureSettings.DocumentsRootPath}/{reference}";
            return shareClient.GetDirectoryClient(path);
        }

        private async Task<ShareDirectoryClient> EnsurePath(string reference)
        {
            ShareDirectoryClient directoryClient = GetBaseDirectoryClient(reference);
            await directoryClient.CreateIfNotExistsAsync();
            return directoryClient;
        }

        private static string SanitizeFileName(string filename)
        {
            string result = string.Empty;
            // These names are not allowed for FileShare names
            List<string> prohibitedNames = new()
            {
                "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8",
                "LPT9", "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7",
                "COM8", "COM9", "PRN", "AUX", "NUL", "CON", "CLOCK$", "..", "."
            };
            //For filename only allow:
            // - all numbers from 0 to 9
            // - all letters from "A" to "Z" and "a" to "z"
            // - letters that belong to spanish: Ñ ñ
            // - special characters _ . - 
            result = Regex.Replace(filename, "[^0-9a-zA-ZñÑ_.-]", "");

            string name = Path.GetFileNameWithoutExtension(result);
            string extension = Path.GetExtension(result);

            foreach (string pName in prohibitedNames)
            {
                if (name == pName)
                {
                    name = $"{name}_fileshare";
                    break;
                }
            }

            result = $"{name}{extension}";
            return result;
        }
    }
}
