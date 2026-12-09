using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using System.Net.Http;
using System.Text;

using L3_WMS_Models.Helper;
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

        public async Task<Usuario?> GetUsuario(int? id)
        {
            if (id == null) return null;
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Usuarios/{id}");
            return await _http.GetFromJsonAsync<Usuario>(fullUri);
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



        public async Task<Usuario?> GetUsuario(int id)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Usuarios/{id}");
            return await _http.GetFromJsonAsync<Usuario>(fullUri);
        }

        public async Task<PagedResult<Usuario>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Usuarios/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));

            var response = await _http.GetFromJsonAsync<PagedResult<Usuario>>(fullUri);
            return response ?? new PagedResult<Usuario>();
        }






        public async Task<Usuario?> SaveRecordAsync(Usuario usuario)
        {
            if (usuario.Id is not null)
            {
                return await UpdateRecordAsync(usuario) ? usuario : null;
            }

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


        public async Task<bool> UpdateRecordAsync(Usuario usuario)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Usuarios/{usuario.Id}");
            var response = await _http.PutAsJsonAsync(fullUri, usuario);
            return response.IsSuccessStatusCode;
        }

        public async Task<bool> DeleteRecordAsync(int? id)
        {
            if (id is null)
            {
                return false;
            }

            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Usuarios/{id}");
            var response = await _http.DeleteAsync(fullUri);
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
