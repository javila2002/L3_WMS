using L3_WMS.Shared.Services;
using L3_WMS_Models;
using System.Net.Http;

namespace L3_WMS.Web.Services
{
    public class ProductosService : IProductosService
    {

            private readonly HttpClient _http;
            private Uri fullUri = null!;



            public ProductosService(IHttpClientFactory factory)
            {
                _http = factory.CreateClient("L3_WMS");

            }

        public async Task<List<Producto>> GetAllRecordsAsync()
        {

            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Productos");
            var response = await _http.GetFromJsonAsync<List<Producto>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }

        }   


        public async Task<Producto?> SaveRecordAsync(Producto Producto)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/productos");

            var content = JsonContent.Create(Producto);
            string jsonString = await content.ReadAsStringAsync(); // Inspect this string
          //  var response = await _http.PostAsync("url", content);


            var response = await _http.PostAsJsonAsync(fullUri, Producto);
            if (response.IsSuccessStatusCode)
            {
                var savedProducto = await response.Content.ReadFromJsonAsync<Producto>();
                return savedProducto;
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
