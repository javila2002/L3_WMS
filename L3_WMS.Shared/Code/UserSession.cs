using L3_WMS.Shared.Pages;
using L3_WMS.Shared.Services;
using L3_WMS_Models;

namespace L3_WMS.Shared.Code
{
    public class UserSession
    {
        public const string UserIDKey = "UserID";
        public const string UserNameKey = "UserName";
        public const string UserEmailKey = "UserEmail";
        public const string RoleNameKey = "RoleName";
        public const string PrivilegesKey = "Privileges";
        public const string DeviceTokenKey = "DeviceToken";

        [Obsolete("Use Get Function")]
        public bool IsLogged { get; private set; } = false;
        [Obsolete("Use Get Function")]
        public string UserID { get; private set; } = "";
        [Obsolete("Use Get Function")]
        public string UserName { get; private set; } = "";
        [Obsolete("Use Get Function")]
        public string UserEmail { get; private set; } = "";
        [Obsolete("Use Get Function")]
        public string RoleName { get; private set; } = "";
        [Obsolete("Use Get Function")]
        public List<string> Privileges { get; private set; } = new List<string>();
        [Obsolete("Use Get Function")]
        public string DeviceToken { get; private set; } = "";

        private ISessionManager _sessionManager = null!;

        public UserSession(ISessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public async Task SaveNewUserSessionAsync(Usuario user)
        {
            //Clear all data from previous sessions
            await EndSessionAsync();

            //Saving data to session
            await _sessionManager.SetDataAsync(UserIDKey, user.Id.ToString()!);
            await _sessionManager.SetDataAsync(UserNameKey, user.NombreCompleto);
            await _sessionManager.SetDataAsync(UserEmailKey, user.Email);
            await _sessionManager.SetDataAsync(RoleNameKey, user.Rol.Name);

            List<string> privileges = new();
            foreach (Privilege privilege in user.Rol.Privileges)
            {
                privileges.Add($"{privilege.ModuleName}.{privilege.PrivilegeName}");
            }
            await _sessionManager.SetDataListAsync(PrivilegesKey, privileges);

            //await LoadSessionAsync();
        }

        [Obsolete("Read individual properties. No need to load session.")]
        public async Task<bool> LoadSessionAsync()
        {
            //UserID = await _sessionManager.GetDataAsync(UserIDKey) ?? string.Empty;
            //UserName = await _sessionManager.GetDataAsync(UserNameKey) ?? string.Empty;
            //UserEmail = await _sessionManager.GetDataAsync(UserEmailKey) ?? string.Empty;
            //RoleName = await _sessionManager.GetDataAsync(RoleNameKey) ?? string.Empty;
            //DeviceToken = await _sessionManager.GetDataAsync(DeviceTokenKey) ?? string.Empty;
            //Privileges = await _sessionManager.GetDataListAsync(PrivilegesKey);
            //if (string.IsNullOrWhiteSpace(UserID))
            //{
            //    IsLogged = false;
                
            //}
            //else
            //{
            //    IsLogged = true;
            //}
            //return IsLogged;
            throw new NotImplementedException();
        }

        public async Task SetDeviceToken(string newToken)
        {
            await _sessionManager.SetDataAsync(DeviceTokenKey, newToken);
        }

        public async Task EndSessionAsync()
        {
            await _sessionManager.DeleteDataAsync(UserIDKey);
            await _sessionManager.DeleteDataAsync(UserNameKey);
            await _sessionManager.DeleteDataAsync(UserEmailKey);
            await _sessionManager.DeleteDataAsync(RoleNameKey);
            await _sessionManager.DeleteDataAsync(DeviceTokenKey);
            await _sessionManager.DeleteDataAsync(PrivilegesKey);
        }

        // These properties will always get the up to date value
        public async Task<bool> IsUserLoggedIn()
        {
            if (string.IsNullOrWhiteSpace(await GetUserID()))
            {
                return false;

            }
            else
            {
                return true;
            }
        }

        public async Task<string> GetUserID()
        {
            return await _sessionManager.GetDataAsync(UserIDKey) ?? string.Empty;
        }

        public async Task<string> GetUserName()
        {
            return await _sessionManager.GetDataAsync(UserNameKey) ?? string.Empty;
        }

        public async Task<string> GetUserEmail()
        {
            return await _sessionManager.GetDataAsync(UserEmailKey) ?? string.Empty;
        }

        public async Task<string> GetRoleName()
        {
            return await _sessionManager.GetDataAsync(RoleNameKey) ?? string.Empty;
        }

        public async Task<string> GetDeviceToken()
        {
            return await _sessionManager.GetDataAsync(DeviceTokenKey) ?? string.Empty;
        }

        public async Task<List<string>> GetPrivileges()
        {
            return await _sessionManager.GetDataListAsync(PrivilegesKey);
        }
    }
}
