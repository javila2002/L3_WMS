using L3_WMS.Shared.Services;
using L3_WMS_Models;

namespace L3_WMS.Web.Services
{
    public class InventoryTransactionsService : IInventoryTransactionsService
    {
        private readonly HttpClient _http;

        public InventoryTransactionsService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<InventarioItemTransaction?> SaveTransactionAsync(InventarioItemTransaction transaction)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/InventoryItemTransactions");
            var response = await _http.PostAsJsonAsync(fullUri, transaction);
            return response.IsSuccessStatusCode
                ? await response.Content.ReadFromJsonAsync<InventarioItemTransaction>()
                : null;
        }
    }
}
