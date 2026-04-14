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

        public bool IsLogged { get; private set; } = false;
        public string UserID { get; private set; } = "";
        public string UserName { get; private set; } = "";
        public string UserEmail { get; private set; } = "";
        public string RoleName { get; private set; } = "";
        public List<string> Privileges { get; private set; } = new List<string>();

        private ISessionManager _sessionManager =null!;

        public void SetSessionManager(ISessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public async Task SaveNewUserSessionAsync(Usuario user)
        {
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

            await LoadSessionAsync();
        }

        public async Task<bool> LoadSessionAsync()
        {
            UserID = await _sessionManager.GetDataAsync(UserIDKey) ?? string.Empty;
            UserName = await _sessionManager.GetDataAsync(UserNameKey) ?? string.Empty;
            UserEmail = await _sessionManager.GetDataAsync(UserEmailKey) ?? string.Empty;
            RoleName = await _sessionManager.GetDataAsync(RoleNameKey) ?? string.Empty;
            Privileges = await _sessionManager.GetDataListAsync(PrivilegesKey);
            if (string.IsNullOrWhiteSpace(UserID))
            {
                IsLogged = false;
                
            }
            else
            {
                IsLogged = true;
            }
            return IsLogged;
        }

        public async Task EndSessionAsync()
        {
            IsLogged = false;
            UserID = "";
            UserName = "";
            UserEmail = "";
            RoleName = "";
            Privileges.Clear();

            await _sessionManager.DeleteDataAsync(UserIDKey);
            await _sessionManager.DeleteDataAsync(UserNameKey);
            await _sessionManager.DeleteDataAsync(UserEmailKey);
            await _sessionManager.DeleteDataAsync(RoleNameKey);
            await _sessionManager.DeleteDataAsync(PrivilegesKey);
        }
    }
}
