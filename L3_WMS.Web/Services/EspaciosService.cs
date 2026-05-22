using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class EspaciosService : IEspaciosService
    {
        private readonly HttpClient _http;

        public EspaciosService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Espacio>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Espacio");
            var response = await _http.GetFromJsonAsync<List<Espacio>>(fullUri);
            return response ?? new List<Espacio>();
        }

        public async Task<List<Espacio>> GetDisponiblesAsync(int? almacenId = null)
        {
            var url = almacenId.HasValue
                ? $"api/Espacio/disponibles?almacenId={almacenId.Value}"
                : "api/Espacio/disponibles";

            Uri fullUri = new Uri(_http.BaseAddress!, url);
            var response = await _http.GetFromJsonAsync<List<Espacio>>(fullUri);
            return response ?? new List<Espacio>();
        }

        public async Task<PagedResult<Espacio>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Espacio/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Espacio>>(fullUri);
            return response ?? new PagedResult<Espacio>();
        }

        public async Task<Espacio?> SaveRecordAsync(Espacio espacio)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Espacio");
            var response = await _http.PostAsJsonAsync(fullUri, espacio);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Espacio>();
            }

            return null;
        }

        public async Task<bool> UpdateRecordAsync(Espacio espacio)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Espacio/{espacio.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, espacio);
            return resp.IsSuccessStatusCode;
        }

        public String Version => "1.0.0";
    }
}