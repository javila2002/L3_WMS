using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using System.Net.Http;
using System.Text;

using L3_WMS_Models.Helper;


namespace L3_WMS.Web.Services
{
    public class OperadoresService : IOperadoresService
    {
        private readonly HttpClient _http;

        public OperadoresService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Operador>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Operadores");
            var response = await _http.GetFromJsonAsync<List<Operador>>(fullUri);
            return response ?? new List<Operador>();
        }

        public async Task<PagedResult<Operador>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Operadores/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Operador>>(fullUri);
            return response ?? new PagedResult<Operador>();
        }

        public async Task<Operador?> SaveRecordAsync(Operador operador)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Operadores");
            var response = await _http.PostAsJsonAsync(fullUri, operador);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Operador>();
            }

            return null;
        }



        public async Task<bool> UpdateRecordAsync(Operador operador)
        {
            return true;
        }

        public string Version => "1.0.0";
    }
}