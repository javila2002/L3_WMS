using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class TarjaTipoOperacionService : ITarjaTipoOperacionService
    {
        private readonly HttpClient _http;

        public TarjaTipoOperacionService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<TarjaTipoOperacion>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/TarjaTipoOperacion");
            var response = await _http.GetFromJsonAsync<List<TarjaTipoOperacion>>(fullUri);
            return response ?? new List<TarjaTipoOperacion>();
        }

        public async Task<TarjaTipoOperacion?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaTipoOperacion/{id}");
            return await _http.GetFromJsonAsync<TarjaTipoOperacion>(fullUri);
        }

        public async Task<TarjaTipoOperacion?> SaveRecordAsync(TarjaTipoOperacion item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/TarjaTipoOperacion");
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<TarjaTipoOperacion>();
            }
            return null;
        }

        public async Task<bool> UpdateRecordAsync(TarjaTipoOperacion item)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaTipoOperacion/{item.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, item);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRecordAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaTipoOperacion/{id}");
            var resp = await _http.DeleteAsync(fullUri);
            return resp.IsSuccessStatusCode;
        }

        public async Task<PagedResult<TarjaTipoOperacion>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/TarjaTipoOperacion/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                L3_WMS.Web.Services.Helper.ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<TarjaTipoOperacion>>(fullUri);
            return response ?? new PagedResult<TarjaTipoOperacion>();
        }

        public string Version => "1.0.0";
    }
}