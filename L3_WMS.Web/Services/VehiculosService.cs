using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using System.Net.Http;
using System.Text;

using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class VehiculosService : IVehiculosService
    {
        private readonly HttpClient _http;

        public VehiculosService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Vehiculo>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Vehiculos");
            var response = await _http.GetFromJsonAsync<List<Vehiculo>>(fullUri);
            return response ?? new List<Vehiculo>();
        }

        public async Task<Vehiculo?> SaveRecordAsync(Vehiculo vehiculo)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Vehiculos");
            var response = await _http.PostAsJsonAsync(fullUri, vehiculo);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Vehiculo>();
            }

            return null;
        }

        public async Task<PagedResult<Vehiculo>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Vehiculos/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Vehiculo>>(fullUri);
            return response ?? new PagedResult<Vehiculo>();
        }
        public async Task<bool> UpdateRecordAsync(Vehiculo vehiculo)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Vehiculos/{vehiculo.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, vehiculo);
            return resp.IsSuccessStatusCode;
        }
        public string Version => "1.0.0";
    }
}