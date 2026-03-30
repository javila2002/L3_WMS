using L3_WMS.Shared.Services;
using L3_WMS_Models;

namespace L3_WMS.Web.Services
{
    public class EmbalajesService : IEmbalajesService
    {
        private readonly HttpClient _http;

        public EmbalajesService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Embalaje>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Embalajes");
            var response = await _http.GetFromJsonAsync<List<Embalaje>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }
        }

        public async Task<Embalaje?> SaveRecordAsync(Embalaje embalaje)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/embalajes");

            var response = await _http.PostAsJsonAsync(fullUri, embalaje);
            if (response.IsSuccessStatusCode)
            {
                var savedEmbalaje = await response.Content.ReadFromJsonAsync<Embalaje>();
                return savedEmbalaje;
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