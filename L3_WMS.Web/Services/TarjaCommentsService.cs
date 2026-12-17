using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS.Shared.Services;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class TarjaCommentsService : ITarjaCommentsService
    {
        private readonly HttpClient _http;

        public TarjaCommentsService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<TarjaComments>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/TarjaComments");
            var response = await _http.GetFromJsonAsync<List<TarjaComments>>(fullUri);
            return response ?? new List<TarjaComments>();
        }

        public async Task<List<TarjaComments>> GetByTarjaIdAsync(int tarjaId)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaComments/by-tarja/{tarjaId}");
            var response = await _http.GetFromJsonAsync<List<TarjaComments>>(fullUri);
            return response ?? new List<TarjaComments>();
        }

        public async Task<TarjaComments?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaComments/{id}");
            return await _http.GetFromJsonAsync<TarjaComments>(fullUri);
        }

        public async Task<TarjaComments?> SaveRecordAsync(TarjaComments item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/TarjaComments");
            item.Usuario = null;
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<TarjaComments>();
            }

            var error = await resp.Content.ReadAsStringAsync();
            throw new HttpRequestException($"[{(int)resp.StatusCode}] {error}");
        }

        public async Task<bool> UpdateRecordAsync(TarjaComments item)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaComments/{item.Id}");
            item.Usuario = null;
            var resp = await _http.PutAsJsonAsync(fullUri, item);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRecordAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaComments/{id}");
            var resp = await _http.DeleteAsync(fullUri);
            return resp.IsSuccessStatusCode;
        }

        public async Task<PagedResult<TarjaComments>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/TarjaComments/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                L3_WMS.Web.Services.Helper.ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<TarjaComments>>(fullUri);
            return response ?? new PagedResult<TarjaComments>();
        }

        public string Version => "1.0.0";
    }
}
