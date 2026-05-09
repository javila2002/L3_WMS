using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS_Models;
using static System.Net.WebRequestMethods;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models.Helper;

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

        public async Task<PagedResult<Compania>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Companias/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Compania>>(fullUri);
            return response ?? new PagedResult<Compania>();
        }

        public Task<Compania?> SaveRecordAsync(Compania ITem)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> UpdateRecordAsync(Compania compania)
        {
            return true;
        }


    }
}
