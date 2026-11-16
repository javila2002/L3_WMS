using L3_WMS_Models;
using L3_WMS.Shared.Services;
using System.Net.Http.Json;
using System.Text;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class ClasificacionService : IClasificacionService
    {
        private readonly HttpClient _http;

        public ClasificacionService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Clasificacion>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/Clasificacion");
            var response = await _http.GetFromJsonAsync<List<Clasificacion>>(fullUri);
            return response ?? new List<Clasificacion>();
        }

        public async Task<Clasificacion?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Clasificacion/{id}");
            return await _http.GetFromJsonAsync<Clasificacion>(fullUri);
        }

        public async Task<Clasificacion?> SaveRecordAsync(Clasificacion item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/Clasificacion");
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<Clasificacion>();
            }
            return null;
        }

        public async Task<bool> UpdateRecordAsync(Clasificacion item)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Clasificacion/{item.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteRecordAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Clasificacion/{id}");
            var resp = await _http.DeleteAsync(fullUri);
            return resp.IsSuccessStatusCode;
        }

        public async Task<PagedResult<Clasificacion>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Clasificacion/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Clasificacion>>(fullUri);
            return response ?? new PagedResult<Clasificacion>();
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
