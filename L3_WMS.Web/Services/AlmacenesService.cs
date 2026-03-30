using L3_WMS.Shared.Services;
using L3_WMS_Models;
using System.Net.Http;

namespace L3_WMS.Web.Services
{
    public class AlmacenesService : IAlmacenesService
    {

            private readonly HttpClient _http;
            private Uri fullUri = null!;



            public AlmacenesService(IHttpClientFactory factory)
            {
                _http = factory.CreateClient("L3_WMS");

            }

        public async Task<List<Almacen>> GetAllRecordsAsync()
        {

            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Almacenes");
            var response = await _http.GetFromJsonAsync<List<Almacen>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }

        }   


        public async Task<Almacen?> SaveRecordAsync(Almacen almacen)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/almacenes");

            var content = JsonContent.Create(almacen);
            string jsonString = await content.ReadAsStringAsync(); // Inspect this string
          //  var response = await _http.PostAsync("url", content);


            var response = await _http.PostAsJsonAsync(fullUri, almacen);
            if (response.IsSuccessStatusCode)
            {
                var savedAlmacen = await response.Content.ReadFromJsonAsync<Almacen>();
                return savedAlmacen;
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
