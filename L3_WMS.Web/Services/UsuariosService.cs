using L3_WMS.Shared.Services;
using L3_WMS_Models;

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

        public async Task<List<Usuario>> GetAllRecordsAsync()
        {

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


        public async Task<Usuario?> SaveRecordAsync(Usuario usuario)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Usuarios");
            var response = await _http.PostAsJsonAsync(fullUri, usuario);
            if (response.IsSuccessStatusCode)
            {
                var savedUsuario = await response.Content.ReadFromJsonAsync<Usuario>();
                return savedUsuario;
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
