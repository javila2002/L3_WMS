using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class EmbalajesService : IEmbalajesService
    {
        private readonly HttpClient _http;

        public EmbalajesService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Embalaje>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Embalajes");
            var response = await _http.GetFromJsonAsync<List<Embalaje>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }
        }

        public async Task<Embalaje?> SaveRecordAsync(Embalaje embalaje)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/embalajes");

            var response = await _http.PostAsJsonAsync(fullUri, embalaje);
            if (response.IsSuccessStatusCode)
            {
                var savedEmbalaje = await response.Content.ReadFromJsonAsync<Embalaje>();
                return savedEmbalaje;
            }
            else
            {
                return null;
            }
        }

        public async Task<PagedResult<Embalaje>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Embalajes/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Embalaje>>(fullUri);
            return response ?? new PagedResult<Embalaje>();
        }

        public async Task<bool> UpdateRecordAsync(Embalaje embalaje)
        {
            return true;
        }
        public String Version
        {
            get
            {
                return "1.0.0";
            }
        }
    }
}