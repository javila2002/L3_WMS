using L3_WMS.Shared.Services;
using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class UploadedFileService: IUploadedFileService
    {
        private readonly HttpClient _http;

        public UploadedFileService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public string Version => throw new NotImplementedException();

        public async Task<List<UploadedFile>> GetAllRecordsAsync()
        {
            Uri fullUri = new(_http.BaseAddress!, $"api/UploadedFiles");
            var response = await _http.GetFromJsonAsync<List<UploadedFile>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }
        }

        public Task<PagedResult<UploadedFile>> GetAllRecordsAsyncPaged(int pageNumber, int pageSize, GridFilter? filter = null, GridSort? sort = null)
        {
            throw new NotImplementedException();
        }

        public async Task<UploadedFile?> SaveRecordAsync(UploadedFile newFile)
        {
            Uri fullUri = new(_http.BaseAddress!, $"api/UploadedFiles");
            var response = await _http.PostAsJsonAsync<UploadedFile>(fullUri, newFile);
            if (response != null && response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<UploadedFile>();
            }
            else
            {
                return null;
            }
        }

        public async Task<OperationResult> ChangeUploadedFileStatus(int id, UploadedFile newFileStatus)
        {
            OperationResult result = new();
            Uri fullUri = new(_http.BaseAddress!, $"api/UploadedFiles/Status/{id}");
            var response = await _http.PutAsJsonAsync(fullUri, newFileStatus);
            if (response.IsSuccessStatusCode)
            {
                result.IsSuccess = true;
            }
            else
            {
                result.ExceptionMessage = $"Status code: {response.StatusCode}. Message: {response.Content}";
            }
            return result;
        }
    }
}
