using Azure.Identity;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Azure.Storage.Sas;
using L3_WMS_Models.Config;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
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

        public string GetFileSASURL(string filePath)
        {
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

        public async Task<byte[]> DownloadFileAsByteArray(string filePath, string fileName)
        {
            // Initialize the ShareClient
            ShareClient share = new ShareClient(_azureSettings.StorageAccountConnectionString, _azureSettings.ShareName);

            // Get a reference to the root directory and then the file
            ShareDirectoryClient directory = share.GetDirectoryClient(_azureSettings.DocumentsRootPath);
            ShareFileClient file = directory.GetFileClient("TestFile.txt");

            // Download the file to the specified local path
            ShareFileDownloadInfo download = await file.DownloadAsync();
            using (MemoryStream stream = new())
            {
                await download.Content.CopyToAsync(stream);
                return stream.ToArray();
            }
        }

        public async Task UploadFile(IBrowserFile browserFile)
        {
            ShareClient shareClient = new ShareClient(_azureSettings.StorageAccountConnectionString, _azureSettings.ShareName);

            ShareDirectoryClient directoryClient = await EnsurePath(shareClient, _azureSettings.DocumentsRootPath);

            string fileName = browserFile.Name;
            ShareFileClient file = directoryClient.GetFileClient(fileName);

            using (Stream stream = browserFile.OpenReadStream(1024*1024*100))
            {
                await file.CreateAsync(stream.Length);
                await file.UploadAsync(stream);
            }
        }

        private async Task<ShareDirectoryClient> EnsurePath(ShareClient shareClient, string folderPath)
        {
            ShareDirectoryClient directoryClient = shareClient.GetDirectoryClient(folderPath);
            await directoryClient.CreateIfNotExistsAsync();
            return directoryClient;
        }
    }
}
