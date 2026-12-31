using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;


namespace L3_WMS.Web.Services
{
    public class TarjasService : ITarjasService
    {
        private readonly HttpClient _http;
        private readonly ILogger<TarjasService> _logger;

        public TarjasService(IHttpClientFactory factory, ILogger<TarjasService> logger)
        {
            _http = factory.CreateClient("L3_WMS");
            _logger = logger;
        }

        public async Task<List<Tarja>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Tarjas");
            var response = await _http.GetFromJsonAsync<List<Tarja>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }
        }

        public async Task<PagedResult<Tarja>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Tarjas/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Tarja>>(fullUri);
            return response ?? new PagedResult<Tarja>();
        }

        public async Task<PagedResult<Tarja>> GetSalidasPagedAsync(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Tarjas/paged?pageNumber={pageNumber}&pageSize={pageSize}&tipoOperacion=Salida" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Tarja>>(fullUri);
            return response ?? new PagedResult<Tarja>();
        }

        public async Task<bool> AplicarAsync(int id, int? usuarioId)
        {
            var query = usuarioId is int uid ? $"?usuarioId={uid}" : string.Empty;
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Tarjas/{id}/aplicar{query}");
            var response = await _http.PostAsync(fullUri, null);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Aplicar tarja {Id} fallo: {Body}", id, await response.Content.ReadAsStringAsync());
            }
            return response.IsSuccessStatusCode;
        }

        public async Task<Tarja?> GetByIdAsync(int id)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Tarjas/{id}");
            return await _http.GetFromJsonAsync<Tarja>(fullUri);
        }

        public async Task<Tarja?> SaveRecordAsync(Tarja tarja)
        {
            if (tarja.Id is int existenteId && existenteId > 0)
            {
                if (!await UpdateRecordAsync(tarja))
                {
                    throw new HttpRequestException("No se pudo actualizar la Tarja.");
                }
                return await GetByIdAsync(existenteId);
            }

            var rutaAlta = tarja.Deliverables is { Count: > 0 } ? "api/tarjas/delivery" : "api/tarjas";
            Uri fullUri = new Uri(_http.BaseAddress!, rutaAlta);

            if (tarja.CreadaPor is not null)
            {
                if ((tarja.CreadaPorId is null or <= 0) && tarja.CreadaPor.Id is > 0)
                {
                    tarja.CreadaPorId = tarja.CreadaPor.Id;
                }
                tarja.CreadaPor = null;
            }

            var content = JsonContent.Create(tarja);
            string jsonString = await content.ReadAsStringAsync();

            var response = await _http.PostAsJsonAsync(fullUri, tarja);
            if (response.IsSuccessStatusCode)
            {
                var savedItem = await response.Content.ReadFromJsonAsync<Tarja>();
                return savedItem;
            }
            else
            {
                string errorMessage = await response.Content.ReadAsStringAsync();
                _logger.LogError("Error al guardar la Tarja. Status {Status}: {Error}", (int)response.StatusCode, errorMessage);
                throw new HttpRequestException($"[{(int)response.StatusCode}] {errorMessage}");
            }
        }

        public async Task<bool> UpdateRecordAsync(Tarja tarja)
        {
            if (tarja.Id is null)
            {
                return false;
            }

            if (tarja.CreadaPor is not null)
            {
                tarja.CreadaPorId ??= tarja.CreadaPor.Id;
                tarja.CreadaPor = null;
            }
            var rutaEdicion = tarja.Deliverables is { Count: > 0 } ? $"api/tarjas/delivery/{tarja.Id}" : $"api/tarjas/{tarja.Id}";
            var response = await _http.PutAsJsonAsync(rutaEdicion, tarja);


            

            return response.IsSuccessStatusCode;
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