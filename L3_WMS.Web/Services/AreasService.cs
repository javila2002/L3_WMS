using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models.Helper;
using L3_WMS_Models;
using static System.Net.WebRequestMethods;
using L3_WMS.Shared.Pages;


namespace L3_WMS.Web.Services
{
    public class AreasService : IAreasService
    {


        private readonly HttpClient _http;
        private Uri fullUri = null!;

        public String Version
        {
            get
            {
                return "1.0.0";
            }
        }


        public AreasService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");

        }
        public async Task<List<Area>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Areas");
            var response = await _http.GetFromJsonAsync<List<Area>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }

        }

        public async Task<PagedResult<Area>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Areas/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Area>>(fullUri);
            return response ?? new PagedResult<Area>();
        }
        public async Task<bool> UpdateRecordAsync(Area Area)
        {
            return true;
        }
        public Task<Area?> SaveRecordAsync(Area ITem)
        {
            throw new NotImplementedException();
        }
    }
}
