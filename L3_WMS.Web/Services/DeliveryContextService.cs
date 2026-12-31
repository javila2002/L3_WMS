using L3_WMS_Models;
using L3_WMS_Models.Helper;
using L3_WMS.Shared.Services;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class DeliveryContextService : IDeliveryContextService
    {
        private readonly HttpClient _http;

        public DeliveryContextService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<DeliveryContext>> GetAllRecordsAsync()
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/DeliveryContext");
            return await _http.GetFromJsonAsync<List<DeliveryContext>>(fullUri) ?? new List<DeliveryContext>();
        }

        public async Task<DeliveryContext?> GetByIdAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/DeliveryContext/{id}");
            return await _http.GetFromJsonAsync<DeliveryContext>(fullUri);
        }

        public async Task<DeliveryContext?> SaveRecordAsync(DeliveryContext item)
        {
            var fullUri = new Uri(_http.BaseAddress!, "api/DeliveryContext");
            var resp = await _http.PostAsJsonAsync(fullUri, item);
            return resp.IsSuccessStatusCode
                ? await resp.Content.ReadFromJsonAsync<DeliveryContext>()
                : null;
        }

        public async Task<bool> UpdateRecordAsync(DeliveryContext item)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/DeliveryContext/{item.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, item);
            return resp.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRecordAsync(int id)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/DeliveryContext/{id}");
            var resp = await _http.DeleteAsync(fullUri);
            return resp.IsSuccessStatusCode;
        }

        public async Task<PagedResult<DeliveryContext>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/DeliveryContext/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                L3_WMS.Web.Services.Helper.ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<DeliveryContext>>(fullUri);
            return response ?? new PagedResult<DeliveryContext>();
        }

        public string Version => "1.0.0";
    }
}
