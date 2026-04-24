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

        public Task<List<UploadedFile>> GetAllRecordsAsync()
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<UploadedFile>> GetAllRecordsAsyncPaged(int pageNumber, int pageSize, GridFilter? filter = null, GridSort? sort = null)
        {
            throw new NotImplementedException();
        }

        public Task<UploadedFile?> SaveRecordAsync(UploadedFile ITem)
        {
            throw new NotImplementedException();
        }
    }
}
