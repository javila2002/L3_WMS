using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS.Shared.Services;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class LoteService : ILoteService
    {
        private readonly HttpClient _http;

        public LoteService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Lote>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/Lotes");
            return await _http.GetFromJsonAsync<List<Lote>>(fullUri) ?? new List<Lote>();
        }

        public async Task<Lote?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Lotes/{id}");
            return await _http.GetFromJsonAsync<Lote>(fullUri);
        }

        public async Task<Lote?> SaveRecordAsync(Lote item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/Lotes");
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            return resp.IsSuccessStatusCode
                ? await resp.Content.ReadFromJsonAsync<Lote>()
                : null;
        }

        public async Task<bool> UpdateRecordAsync(Lote item)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Lotes/{item.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, item);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRecordAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Lotes/{id}");
            var resp = await _http.DeleteAsync(fullUri);
            return resp.IsSuccessStatusCode;
        }

        public async Task<PagedResult<Lote>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Lotes/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                L3_WMS.Web.Services.Helper.ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Lote>>(fullUri);
            return response ?? new PagedResult<Lote>();
        }

        public async Task<List<Lote>> GetConExistenciaAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/Lotes/con-existencia");
            return await _http.GetFromJsonAsync<List<Lote>>(fullUri) ?? new List<Lote>();
        }

        public string Version => "1.0.0";
    }
}
