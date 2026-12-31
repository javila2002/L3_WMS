using L3_WMS.Shared.Services;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using Microsoft.JSInterop;

namespace L3_WMS.Web.Services
{
    public class FileManagementOnPremService: IFileManagementOnPremService
    {
        private readonly HttpClient _http;

        public FileManagementOnPremService(IHttpClientFactory factory)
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

        public async Task<OperationResult> DeleteFileFromServer(int fileId)
        {
            OperationResult result = new();
            Uri fullUri = new(_http.BaseAddress!, $"api/FileManagementOnPrem/{fileId}");
            var response = await _http.DeleteAsync(fullUri);
            if (response.IsSuccessStatusCode)
            {
                result.IsSuccess = true;
            }
            else
            {
                result.ExceptionMessage = await response.Content.ReadAsStringAsync();
            }
            return result;
        }

        public Task<PagedResult<UploadedFile>> GetAllRecordsAsyncPaged(int pageNumber, int pageSize, GridFilter? filter = null, GridSort? sort = null)
        {
            throw new NotImplementedException();
        }

        public async Task<OperationResult> ConfirmFileSave(int fileId)
        {
            OperationResult result = new();
            Uri fullUri = new(_http.BaseAddress!, $"api/FileManagementOnPrem/{fileId}/ConfirmSave");
            var response = await _http.GetAsync(fullUri);
            if (response.IsSuccessStatusCode)
            {
                result.IsSuccess = true;
            }
            else
            {
                result.ExceptionMessage = await response.Content.ReadAsStringAsync();
            }
            return result;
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

        //public async Task<OperationResult> ChangeUploadedFileStatus(int id, UploadedFile newFileStatus)
        //{
        //    OperationResult result = new();
        //    Uri fullUri = new(_http.BaseAddress!, $"api/UploadedFiles/Status/{id}");
        //    var response = await _http.PutAsJsonAsync(fullUri, newFileStatus);
        //    if (response.IsSuccessStatusCode)
        //    {
        //        result.IsSuccess = true;
        //    }
        //    else
        //    {
        //        result.ExceptionMessage = $"Status code: {response.StatusCode}. Message: {response.Content}";
        //    }
        //    return result;
        //}

        public async Task<OperationResultValue<UploadedFile>> UploadFile(MemoryStream file, string fileName, int tarjaID, string descripcion = "")
        {
            OperationResultValue<UploadedFile> result = new();
            Uri fullUri = new(_http.BaseAddress!, $"api/FileManagementOnPrem");
            var content = new MultipartFormDataContent();

            var fileContent = new StreamContent(file);

            content.Add(fileContent, "file", fileName);
            content.Add(new StringContent(tarjaID.ToString()), "tarjaId");
            content.Add(new StringContent(descripcion ?? string.Empty), "descripcion");

            var response = await _http.PostAsync(fullUri, content);

            if (response.IsSuccessStatusCode)
            {
                result.Value = await response.Content.ReadFromJsonAsync<UploadedFile>();
                result.IsSuccess = true;
            }
            else
            {
                result.ExceptionMessage = await response.Content.ReadAsStringAsync();
            }

            return result;
        }

        public async Task<List<UploadedFile>> GetAllFilesByTarja(int tarjaId)
        {
            Uri fullUri = new(_http.BaseAddress!, $"api/UploadedFiles/byTarja/{tarjaId}");
            var response = await _http.GetFromJsonAsync<List<UploadedFile>>(fullUri);
            if (response != null)
            {
                return response;
            }
            else
            {
                return [];//if somehow is null, just return an empty list
            }
        }

        public async Task<DotNetStreamReference?> DownloadFile(int fileId)
        {
            Uri fullUri = new(_http.BaseAddress!, $"api/FileManagementOnPrem/{fileId}/Download");
            var response = await _http.GetAsync(fullUri);
            if (response.IsSuccessStatusCode)
            {
                var fileStream = await response.Content.ReadAsStreamAsync();
                var streamRef = new DotNetStreamReference(fileStream);
                return streamRef;
            }
            return null;
            //on calling method, use:
            // await JS.InvokeVoidAsync("downloadFileFromStream", "filename.ext", streamRef);
            // to save file


            //var response = await _http.GetAsync(fullUri);
            //if (response.IsSuccessStatusCode)
            //{
            //    return await response.Content.ReadAsStringAsync();
            //}
            //else
            //{
            //    return string.Empty;
            //}
        }
        public Task<bool> UpdateRecordAsync(UploadedFile ITem)
        {
            throw new NotImplementedException();
        }
    }
}
