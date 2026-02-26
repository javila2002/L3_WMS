using L3_WMS.Shared.Services;
using L3_WMS_Models;
using static System.Net.WebRequestMethods;
using System.ComponentModel;

namespace L3_WMS.Web.Services
{
    public class UsuariosService : IUsuariosService
    {

        private readonly HttpClient _http;
        private Uri fullUri = null!;



        public UsuariosService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");

        }

        public async Task<List<Usuario>> GetUsuarios() {

            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Usuarios");
            var response = await _http.GetFromJsonAsync<List<Usuario>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }

        }
        
        
    }
}
