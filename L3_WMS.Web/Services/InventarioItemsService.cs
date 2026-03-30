using L3_WMS.Shared.Services;
using L3_WMS_Models;

namespace L3_WMS.Web.Services
{
    public class InventarioItemsService : IInventarioItemsService
    {
        private readonly HttpClient _http;

        public InventarioItemsService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<InventarioItem>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/InventarioItems");
            var response = await _http.GetFromJsonAsync<List<InventarioItem>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }
        }

        public async Task<InventarioItem?> SaveRecordAsync(InventarioItem inventarioItem)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/inventarioitems");

            var response = await _http.PostAsJsonAsync(fullUri, inventarioItem);
            if (response.IsSuccessStatusCode)
            {
                var savedItem = await response.Content.ReadFromJsonAsync<InventarioItem>();
                return savedItem;
            }
            else
            {
                return null;
            }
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