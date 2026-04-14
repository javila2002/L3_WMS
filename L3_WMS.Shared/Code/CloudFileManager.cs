using Azure.Identity;
using L3_WMS_Models.Config;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;
using Microsoft.Graph;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Code
{
    public class CloudFileManager
    {
        private AzureSettings _azureSettings;

        public CloudFileManager(IOptions<AzureSettings> azureSettings) 
        {
            _azureSettings = azureSettings.Value;
            
        }

        public GraphServiceClient InitFileManager()
        {
            var options = new TokenCredentialOptions { AuthorityHost = AzureAuthorityHosts.AzurePublicCloud };
            var credential = new ClientSecretCredential(_azureSettings.TenantId, _azureSettings.ClientId, _azureSettings.ClientSecret, options);
            var graphClient = new GraphServiceClient(credential);
            return graphClient;
        }

        public async Task UploadSmallFile(IBrowserFile browserFile)
        {
            var graphClient =  InitFileManager();

            using (var fileStream = browserFile.OpenReadStream(maxAllowedSize: 1024 * 1024 * 4))
            {
                // Upload directly to the root folder
                //await graphClient.Me.Drive.Root
                //    .ItemWithPath("yourfile.txt")
                //    .Content
                //    .PutAsync(fileStream);
                var drive = await graphClient.Users[_azureSettings.UserId].Drive.GetAsync();
                if (drive == null)
                {
                    throw new Exception("No drive was related to defined Graph Service Client and User ID");
                }
                var driveId = drive.Id;

                await graphClient.Drives[driveId]
                    .Items["root"]
                    .ItemWithPath(browserFile.Name)
                    .Content
                    .PutAsync(fileStream);
            }
        }
    }
}
