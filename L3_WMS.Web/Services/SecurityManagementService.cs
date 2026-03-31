using L3_WMS.Shared.Services;
using L3_WMS_Models;
using L3_WMS_Models.PasswordManagement;

namespace L3_WMS.Web.Services
{
    public class SecurityManagementService: ISecurityManagementService
    {
        private readonly HttpClient _http;
        private Uri fullUri = null!;
        public SecurityManagementService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");

        }

        public async Task<bool> IsEmailAllowedForPasswordChangeAsync(UserPasswordData pData)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement?email={pData.UserEmail}&resetToken={pData.Token}");
            var response = await _http.GetFromJsonAsync<bool>(fullUri);
            return response;
        }

        public async Task<bool> SubmitPasswordChangeAsync(UserPasswordData pData)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement");
            var response = await _http.PutAsJsonAsync(fullUri, pData);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
        }

        public async Task<Usuario?> DoLoginAsync(UserPasswordData pData)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement/login");
            var response = await _http.PostAsJsonAsync(fullUri, pData);
            Usuario? userData = null;
            if (response.IsSuccessStatusCode)
            {
                userData = await response.Content.ReadFromJsonAsync<Usuario>();
            }
            return userData;
        }

        public async Task<string> RequestPasswordResetAsync(UserPasswordData pData)
        {
            string token = "";
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement");
            var response = await _http.PostAsJsonAsync(fullUri, pData);
            if (response.IsSuccessStatusCode)
            {
                token = await response.Content.ReadAsStringAsync();
            }
            return token;
        }

        //public async Task<List<Role>> GetAllRecordsAsync()
        //{

        //    Uri fullUri = new Uri(_http.BaseAddress!, $"api/Roles");
        //    var response = await _http.GetFromJsonAsync<List<Role>>(fullUri);
        //    if (response != null)
        //    {
        //        return response!;
        //    }
        //    else
        //    {
        //        return null!;
        //    }
        //}
    }
}
