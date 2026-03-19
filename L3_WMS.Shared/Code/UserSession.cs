using L3_WMS.Shared.Services;
using L3_WMS_Models;
using L3_WMS_Models.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Code
{
    public class UserSession
    {
        private const string UserIDKey = "UserID";
        private const string UserNameKey = "UserName";
        private const string UserEmailKey = "UserEmail";
        private const string PrivilegesKey = "Privileges";

        public string UserID { get; private set; } = "";
        public string UserName { get; private set; } = "";
        public string UserEmail { get; private set; } = "";
        public List<string> Privileges { get; private set; } = new List<string>();

        private ISessionManager _sessionManager;

        public UserSession(ISessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public async Task SaveNewUserSessionAsync(Usuario user)
        {
            //Saving data to session
            await _sessionManager.SetDataAsync(UserIDKey, user.Id.ToString()!);
            await _sessionManager.SetDataAsync(UserNameKey, user.NombreCompleto);
            await _sessionManager.SetDataAsync(UserEmailKey, user.Email);
            List<string> privileges = new();
            foreach (Privilege privilege in user.Rol.Privileges)
            {
                privileges.Add($"{privilege.ModuleName}.{privilege.PrivilegeName}");
            }
            await _sessionManager.SetDataListAsync(PrivilegesKey, privileges);

            await LoadSessionAsync();
        }

        public async Task LoadSessionAsync()
        {
            UserID = await _sessionManager.GetDataAsync(UserIDKey) ?? string.Empty;
            UserName = await _sessionManager.GetDataAsync(UserNameKey) ?? string.Empty;
            UserEmail = await _sessionManager.GetDataAsync(UserEmailKey) ?? string.Empty;
            Privileges = await _sessionManager.GetDataListAsync(PrivilegesKey);
        }

        public async Task EndSessionAsync()
        {
            UserID = "";
            UserName = "";
            UserEmail = "";
            Privileges.Clear();

            await _sessionManager.DeleteDataAsync(UserIDKey);
            await _sessionManager.DeleteDataAsync(UserNameKey);
            await _sessionManager.DeleteDataAsync(UserEmailKey);
            await _sessionManager.DeleteDataAsync(PrivilegesKey);
        }
    }
}
