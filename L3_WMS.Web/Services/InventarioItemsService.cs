using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Pages;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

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

        public async Task<PagedResult<InventarioItem>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/InventarioItems/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<InventarioItem>>(fullUri);
            return response ?? new PagedResult<InventarioItem>();
        }


        public async Task<InventarioItem?> SaveRecordAsync(InventarioItem inventarioItem)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/inventarioitems");

            var content = JsonContent.Create(inventarioItem);
            string jsonString = await content.ReadAsStringAsync(); // Inspect this string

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

        public async Task<bool> UpdateRecordAsync(InventarioItem inventarioItem)
        {
            if (inventarioItem.Id is null)
            {
                return false;
            }

            var response = await _http.PutAsJsonAsync($"api/InventarioItems/{inventarioItem.Id}", inventarioItem);
            return response.IsSuccessStatusCode;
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