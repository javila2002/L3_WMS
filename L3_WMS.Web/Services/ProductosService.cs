using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using System.Net.Http;
using System.Text;

using L3_WMS_Models.Helper;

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


        public async Task<PagedResult<Producto>> GetAllRecordsAsyncPaged(
              int pageNumber
            , int pageSize
            , GridFilter? filter = null
            , GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Productos/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Producto>>(fullUri);
            return response ?? new PagedResult<Producto>();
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


        public async Task<bool> UpdateRecordAsync(Producto producto)
        {
            var fullUri = new Uri(_http.BaseAddress!, $"api/Productos/{producto.Id}");
            var resp = await _http.PutAsJsonAsync(fullUri, producto);
            if (resp.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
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
