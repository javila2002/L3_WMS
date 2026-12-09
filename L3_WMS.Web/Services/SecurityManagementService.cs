using L3_WMS.Shared.Services;
using L3_WMS_Models;
using L3_WMS_Models.PasswordManagement;

namespace L3_WMS.Web.Services
{
    public class SecurityManagementService: ISecurityManagementService
    {
        private readonly HttpClient _http;
        private Uri fullUri = null!;

        public string? LastErrorMessage { get; private set; }

        public SecurityManagementService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");

        }

        public async Task<bool> IsEmailAllowedForPasswordChangeAsync(UserPasswordData pData)
        {
            var email = Uri.EscapeDataString(pData.UserEmail?.Trim() ?? string.Empty);
            var token = Uri.EscapeDataString(pData.Token?.Trim().Trim('"') ?? string.Empty);
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement?email={email}&resetToken={token}");
            var response = await _http.GetFromJsonAsync<bool>(fullUri);
            return response;
        }

        public async Task<bool> SubmitPasswordChangeAsync(UserPasswordData pData)
        {
            LastErrorMessage = null;
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement");
            var response = await _http.PutAsJsonAsync(fullUri, pData);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            LastErrorMessage = await ReadErrorAsync(response);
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
            LastErrorMessage = null;
            string token = "";
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement");
            var response = await _http.PostAsJsonAsync(fullUri, pData);
            if (response.IsSuccessStatusCode)
            {
                token = await response.Content.ReadAsStringAsync();
                token = token.Trim().Trim('"');
            }
            else
            {
                LastErrorMessage = await ReadErrorAsync(response);
            }
            return token;
        }

        public async Task<bool> CheckEmailExistsAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement/check-email?email={Uri.EscapeDataString(email)}");
                return await _http.GetFromJsonAsync<bool>(fullUri);
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> IsDummyPasswordAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                Uri fullUri = new Uri(_http.BaseAddress!, $"api/PasswordManagement/is-dummy-password?email={Uri.EscapeDataString(email)}");
                return await _http.GetFromJsonAsync<bool>(fullUri);
            }
            catch
            {
                return false;
            }
        }

        private static async Task<string?> ReadErrorAsync(HttpResponseMessage response)
        {
            try
            {
                var content = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(content))
                {
                    return content.Trim().Trim('"');
                }
            }
            catch
            {
            }
            return null;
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
