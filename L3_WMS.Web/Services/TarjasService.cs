using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;


namespace L3_WMS.Web.Services
{
    public class TarjasService : ITarjasService
    {
        private readonly HttpClient _http;

        public TarjasService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Tarja>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Tarjas");
            var response = await _http.GetFromJsonAsync<List<Tarja>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }
        }

        public async Task<PagedResult<Tarja>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Tarjas/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Tarja>>(fullUri);
            return response ?? new PagedResult<Tarja>();
        }

        public async Task<Tarja?> SaveRecordAsync(Tarja tarja)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/tarjas");

            var content = JsonContent.Create(tarja);
            string jsonString = await content.ReadAsStringAsync();

            var response = await _http.PostAsJsonAsync(fullUri, tarja);
            if (response.IsSuccessStatusCode)
            {
                var savedItem = await response.Content.ReadFromJsonAsync<Tarja>();
                return savedItem;
            }
            else
            {
                string errorMessage = await response.Content.ReadAsStringAsync();
                return null;
            }
        }

        public async Task<bool> UpdateRecordAsync(Tarja tarja)
        {
            if (tarja.Id is null)
            {
                return false;
            }
            
            var response = await _http.PutAsJsonAsync($"api/tarjas/{tarja.Id}", tarja);


            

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