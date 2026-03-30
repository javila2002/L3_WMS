using L3_WMS_Models;
using L3_WMS.Shared.Services;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class ItemEstadoService : IItemEstadoService
    {
        private readonly HttpClient _http;

        public ItemEstadoService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<ItemEstado>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/ItemEstado");
            var response = await _http.GetFromJsonAsync<List<ItemEstado>>(fullUri);
            return response ?? new List<ItemEstado>();
        }

        public async Task<ItemEstado?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/ItemEstado/{id}");
            return await _http.GetFromJsonAsync<ItemEstado>(fullUri);
        }

        public async Task<ItemEstado?> SaveRecordAsync(ItemEstado item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/ItemEstado");
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<ItemEstado>();
            }
            return null;
        }

        public async Task<ItemEstado?> UpdateRecordAsync(ItemEstado item)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/ItemEstado/{item.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<ItemEstado>();
            }
            return null;
        }

        public async Task<bool> DeleteRecordAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/ItemEstado/{id}");
            var resp = await _http.DeleteAsync(fullUri);
            return resp.IsSuccessStatusCode;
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
