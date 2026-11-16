using L3_WMS.Shared.Services;
using L3_WMS_Models;
using Microsoft.AspNetCore.Components.Forms;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class InventoryBatchFileService : IInventoryBatchFileService
    {
        private const long MaxFileSize = 100 * 1024 * 1024;

        private readonly HttpClient _httpClient;

        public InventoryBatchFileService(IHttpClientFactory factory)
        {
            _httpClient = factory.CreateClient("L3_WMS");
        }

        public async Task<InventoryBatchFile> UploadAsync(
            IBrowserFile file,
            InventoryBatchFile batch)
        {
            using var content = new MultipartFormDataContent();
            using var stream = file.OpenReadStream(MaxFileSize);
            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(
                string.IsNullOrWhiteSpace(file.ContentType)
                    ? "application/octet-stream"
                    : file.ContentType);

            content.Add(fileContent, "file", file.Name);
            content.Add(new StringContent(batch.Folio ?? string.Empty), "folio");
            content.Add(new StringContent(batch.Observaciones ?? string.Empty), "observaciones");

            var response = await _httpClient.PostAsync("api/InventoryBatchFile/upload", content);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<InventoryBatchFile>()
                ?? throw new InvalidOperationException("La respuesta del servidor no contiene datos.");
        }

        public async Task<List<InventoryBatchFile>> GetAllAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<InventoryBatchFile>>("api/InventoryBatchFile")
                ?? new List<InventoryBatchFile>();
        }

        public async Task<InventoryBatchFile?> GetByIdAsync(int id)
        {
            return await _httpClient.GetFromJsonAsync<InventoryBatchFile>($"api/InventoryBatchFile/{id}");
        }

        public async Task ProcessAsync(int id)
        {
            var response = await _httpClient.PostAsync($"api/InventoryBatchFile/process/{id}", null);
            response.EnsureSuccessStatusCode();
        }
    }
}
