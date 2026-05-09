using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Pages;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using System.Net.Http;
using System.Text;
namespace L3_WMS.Web.Services
{
    public class TransportistasService : ITransportistasService
    {
        private readonly HttpClient _http;

        public TransportistasService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Transportista>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Transportistas");
            var response = await _http.GetFromJsonAsync<List<Transportista>>(fullUri);
            return response ?? new List<Transportista>();
        }

        public async Task<PagedResult<Transportista>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Transportistas/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Transportista>>(fullUri);
            return response ?? new PagedResult<Transportista>();
        }

        public async Task<Transportista?> SaveRecordAsync(Transportista transportista)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Transportistas");
            var response = await _http.PostAsJsonAsync(fullUri, transportista);


            var content = JsonContent.Create(transportista);
            string jsonString = await content.ReadAsStringAsync(); // Inspect this string



            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Transportista>();
            }

            return null;
        }


        public async Task<bool> UpdateRecordAsync(Transportista transportista)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Transportistas/{transportista.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, transportista);
            if (resp.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
        }

        public string Version => "1.0.0";

      
    }
}