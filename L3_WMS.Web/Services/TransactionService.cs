using L3_WMS.Shared.Services;
using L3_WMS_Models;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly HttpClient _http;

        public TransactionService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<InventarioItemTransaction>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/Transactions");
            var response = await _http.GetFromJsonAsync<List<InventarioItemTransaction>>(fullUri);
            return response ?? new List<InventarioItemTransaction>();
        }

        public async Task<InventarioItemTransaction?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Transactions/{id}");
            return await _http.GetFromJsonAsync<InventarioItemTransaction>(fullUri);
        }

        public async Task<InventarioItemTransaction?> SaveRecordAsync(InventarioItemTransaction item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/Transactions");
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            if (resp.IsSuccessStatusCode)
            {
                return await resp.Content.ReadFromJsonAsync<InventarioItemTransaction>();
            }

            var error = await resp.Content.ReadAsStringAsync();
            throw new HttpRequestException($"[{(int)resp.StatusCode}] {error}");
        }

        public async Task<bool> DeleteRecordAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Transactions/{id}");
            var resp = await _http.DeleteAsync(fullUri);
            return resp.IsSuccessStatusCode;
        }
    }
}
