using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using System.Net.Http.Json;

namespace L3_WMS.Web.Services
{
    public class EmbarquesService : IEmbarquesService
    {
        private readonly HttpClient _http;

        public EmbarquesService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Embarque>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Embarques");
            var response = await _http.GetFromJsonAsync<List<Embarque>>(fullUri);
            return response ?? new List<Embarque>();
        }

        public async Task<PagedResult<Embarque>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Embarques/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Embarque>>(fullUri);
            return response ?? new PagedResult<Embarque>();
        }

        public async Task<Embarque?> SaveRecordAsync(Embarque embarque)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Embarques");
            var response = await _http.PostAsJsonAsync(fullUri, embarque);

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<Embarque>();
            }

            return null;
        }

        public Task<bool> UpdateRecordAsync(Embarque ITem)
        {
            throw new NotImplementedException();
        }

        public async Task<List<Embarque>> GetConExistenciaAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Embarques/con-existencia");
            var response = await _http.GetFromJsonAsync<List<Embarque>>(fullUri);
            return response ?? new List<Embarque>();
        }

        public string Version => "1.0.0";
    }
}