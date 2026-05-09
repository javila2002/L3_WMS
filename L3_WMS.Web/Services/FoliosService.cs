using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class FoliosService : IFoliosService
    {
        private readonly HttpClient _http;

        public FoliosService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Folio>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Folios");
            var response = await _http.GetFromJsonAsync<List<Folio>>(fullUri);
            return response ?? new List<Folio>();
        }

        public async Task<PagedResult<Folio>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Folios/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Folio>>(fullUri);
            return response ?? new PagedResult<Folio>();
        }

        public async Task<Folio?> SaveRecordAsync(Folio folio)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Folios");
            var response = await _http.PostAsJsonAsync(fullUri, folio);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Folio>();
            }

            return null;
        }

        public async Task<bool> UpdateRecordAsync(Folio folio)
        {
            if (folio.Id is null)
            {
                return false;
            }

            var response = await _http.PutAsJsonAsync($"api/Folios/{folio.Id}", folio);
            return response.IsSuccessStatusCode;
        }
        
        public string Version => "1.0.0";
    }
}
