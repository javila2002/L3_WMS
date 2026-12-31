using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class IdentificadoresService : IIdentificadoresService
    {
        private readonly HttpClient _http;

        public IdentificadoresService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Identificador>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Identificadores");
            var response = await _http.GetFromJsonAsync<List<Identificador>>(fullUri);
            return response ?? new List<Identificador>();
        }

        public async Task<PagedResult<Identificador>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Identificadores/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Identificador>>(fullUri);
            return response ?? new PagedResult<Identificador>();
        }

        public async Task<Identificador?> SaveRecordAsync(Identificador identificador)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Identificadores");
            var response = await _http.PostAsJsonAsync(fullUri, identificador);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Identificador>();
            }

            return null;
        }

        public async Task<bool> UpdateRecordAsync(Identificador identificador)
        {
            if (identificador.Id is null)
            {
                return false;
            }

            var response = await _http.PutAsJsonAsync($"api/Identificadores/{identificador.Id}", identificador);
            return response.IsSuccessStatusCode;
        }


        public async Task<List<Identificador>> GetConExistenciaAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Identificadores/con-existencia");
            var response = await _http.GetFromJsonAsync<List<Identificador>>(fullUri);
            return response ?? new List<Identificador>();
        }

        public string Version => "1.0.0";
    }
}