using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class SettingsService : ISettingsService
    {
        private readonly HttpClient _http;

        public SettingsService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Settings>> GetAllRecordsAsync()
        {
            var uri = new Uri(_http.BaseAddress!, "api/Settings");
            return await _http.GetFromJsonAsync<List<Settings>>(uri) ?? new List<Settings>();
        }

        public async Task<List<Settings>> GetByFamilyAsync(SettingFamily family)
        {
            var uri = new Uri(_http.BaseAddress!, $"api/Settings?family={family}");
            return await _http.GetFromJsonAsync<List<Settings>>(uri) ?? new List<Settings>();
        }

        public async Task<PagedResult<Settings>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            var uri = new Uri(_http.BaseAddress!, $"api/Settings/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));
            return await _http.GetFromJsonAsync<PagedResult<Settings>>(uri) ?? new PagedResult<Settings>();
        }

        public async Task<Settings?> SaveRecordAsync(Settings item)
        {
            var uri = new Uri(_http.BaseAddress!, "api/Settings");
            var response = await _http.PostAsJsonAsync(uri, item);
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Settings>();
            }
            return null;
        }

        public async Task<bool> UpdateRecordAsync(Settings item)
        {
            var uri = new Uri(_http.BaseAddress!, $"api/Settings/{item.Id}");
            var resp = await _http.PutAsJsonAsync(uri, item);
            return resp.IsSuccessStatusCode;
        }

        public String Version => "1.0.0";
    }
}
