using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class TarjaSolicitudService : ITarjaSolicitudService
    {
        private readonly HttpClient _http;

        public TarjaSolicitudService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<TarjaSolicitud>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/TarjaSolicitud");
            return await _http.GetFromJsonAsync<List<TarjaSolicitud>>(fullUri) ?? new List<TarjaSolicitud>();
        }

        public async Task<TarjaSolicitud?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaSolicitud/{id}");
            return await _http.GetFromJsonAsync<TarjaSolicitud>(fullUri);
        }

        public async Task<TarjaSolicitud?> SaveRecordAsync(TarjaSolicitud item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/TarjaSolicitud");
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<TarjaSolicitud>();
            }
            return null;
        }

        public async Task<bool> UpdateRecordAsync(TarjaSolicitud item)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaSolicitud/{item.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, item);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> EnviarAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaSolicitud/{id}/enviar");
            var resp = await _http.PostAsync(fullUri, null);
            return resp.IsSuccessStatusCode;
        }

        public async Task<TarjaSolicitud?> GenerarAsync(int id, int? usuarioId)
        {
            var query = usuarioId.HasValue ? $"?usuarioId={usuarioId.Value}" : string.Empty;
            var fullUri = new Uri(_http.BaseAddress!, $"api/TarjaSolicitud/{id}/generar{query}");
            var resp = await _http.PostAsync(fullUri, null);
            return resp.IsSuccessStatusCode ? await resp.Content.ReadFromJsonAsync<TarjaSolicitud>() : null;
        }

        public async Task SincronizarAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/TarjaSolicitud/sincronizar");
            await _http.PostAsync(fullUri, null);
        }

        public async Task<PagedResult<TarjaSolicitud>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/TarjaSolicitud/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                L3_WMS.Web.Services.Helper.ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<TarjaSolicitud>>(fullUri);
            return response ?? new PagedResult<TarjaSolicitud>();
        }

        public string Version => "1.0.0";
    }
}
