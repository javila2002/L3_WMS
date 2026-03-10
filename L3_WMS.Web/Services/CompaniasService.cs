using L3_WMS.Shared.Services;
using L3_WMS_Models;
using static System.Net.WebRequestMethods;

namespace L3_WMS.Web.Services
{
    public class CompaniasService : ICompaniaService
    {


        private readonly HttpClient _http;
        private Uri fullUri = null!;

        public String Version
        {
            get
            {
                return "1.0.0";
            }
        }


        public CompaniasService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");

        }
        public async Task<List<Compania>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Companias");
            var response = await _http.GetFromJsonAsync<List<Compania>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }

        }

        public Task<Compania?> SaveRecordAsync(Compania ITem)
        {
            throw new NotImplementedException();
        }
    }
}
