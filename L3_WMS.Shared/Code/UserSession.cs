using System;
using System.Collections.Generic;
using System.Threading.Tasks;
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
        public const string IsSystemRoleKey = "IsSystemRole";

        public bool IsLogged { get; private set; } = false;
        public string UserID { get; private set; } = "";
        public string UserName { get; private set; } = "";
        public string UserEmail { get; private set; } = "";
        public string RoleName { get; private set; } = "";
        public List<string> Privileges { get; private set; } = new List<string>();
        public string DeviceToken { get; private set; } = "";
        public bool IsSystemRole { get; private set; } = false;

        private ISessionManager _sessionManager = null!;

        public UserSession()
        {
        }

        public UserSession(ISessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public void SetSessionManager(ISessionManager sessionManager)
        {
            _sessionManager = sessionManager;
        }

        public async Task SaveNewUserSessionAsync(Usuario user)
        {
            // Clear all data from previous sessions
            await EndSessionAsync();

            if (_sessionManager != null && user != null)
            {
                // Saving data to session
                await _sessionManager.SetDataAsync(UserIDKey, user.Id.ToString());
                await _sessionManager.SetDataAsync(UserNameKey, user.NombreCompleto ?? "");
                await _sessionManager.SetDataAsync(UserEmailKey, user.Email ?? "");
                await _sessionManager.SetDataAsync(RoleNameKey, user?.Rol?.Nombre ?? "");
                await _sessionManager.SetDataAsync(IsSystemRoleKey, (user?.Rol?.SystemRole == true).ToString());

                List<string> privileges = new();
                if (user?.Rol?.SystemRole == true)
                {
                    foreach (ModuleName mod in Enum.GetValues(typeof(ModuleName)))
                    {
                        privileges.Add($"{mod}.CanCreate");
                        privileges.Add($"{mod}.CanRead");
                        privileges.Add($"{mod}.CanExecute");
                        privileges.Add($"{mod}.CanModify");
                        privileges.Add($"{mod}.CanDelete");
                    }
                }
                else if (user?.Rol?.Privileges != null)
                {
                    foreach (Privilege privilege in user.Rol.Privileges)
                    {
                        privileges.Add($"{privilege.ModuleName}.{privilege.Nombre}");
                        if (privilege.CanCreate) privileges.Add($"{privilege.ModuleName}.CanCreate");
                        if (privilege.CanExecute)
                        {
                            privileges.Add($"{privilege.ModuleName}.CanExecute");
                            privileges.Add($"{privilege.ModuleName}.CanRead");
                        }
                        if (privilege.CanModify) privileges.Add($"{privilege.ModuleName}.CanModify");
                        if (privilege.CanDelete) privileges.Add($"{privilege.ModuleName}.CanDelete");
                    }
                }
                await _sessionManager.SetDataListAsync(PrivilegesKey, privileges);

                await LoadSessionAsync();
            }
        }

        public async Task<bool> LoadSessionAsync()
        {
            if (_sessionManager == null)
            {
                IsLogged = false;
                return false;
            }

            UserID = await _sessionManager.GetDataAsync(UserIDKey) ?? string.Empty;
            UserName = await _sessionManager.GetDataAsync(UserNameKey) ?? string.Empty;
            UserEmail = await _sessionManager.GetDataAsync(UserEmailKey) ?? string.Empty;
            RoleName = await _sessionManager.GetDataAsync(RoleNameKey) ?? string.Empty;
            DeviceToken = await _sessionManager.GetDataAsync(DeviceTokenKey) ?? string.Empty;
            Privileges = await _sessionManager.GetDataListAsync(PrivilegesKey) ?? new List<string>();
            var isSys = await _sessionManager.GetDataAsync(IsSystemRoleKey);
            IsSystemRole = !string.IsNullOrEmpty(isSys) && bool.TryParse(isSys, out var systemVal) && systemVal;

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

        public async Task SetDeviceToken(string newToken)
        {
            if (_sessionManager != null)
            {
                await _sessionManager.SetDataAsync(DeviceTokenKey, newToken);
            }
            DeviceToken = newToken;
        }

        public async Task EndSessionAsync()
        {
            IsLogged = false;
            UserID = "";
            UserName = "";
            UserEmail = "";
            RoleName = "";
            DeviceToken = "";
            Privileges.Clear();
            IsSystemRole = false;

            if (_sessionManager != null)
            {
                await _sessionManager.DeleteDataAsync(UserIDKey);
                await _sessionManager.DeleteDataAsync(UserNameKey);
                await _sessionManager.DeleteDataAsync(UserEmailKey);
                await _sessionManager.DeleteDataAsync(RoleNameKey);
                await _sessionManager.DeleteDataAsync(DeviceTokenKey);
                await _sessionManager.DeleteDataAsync(PrivilegesKey);
                await _sessionManager.DeleteDataAsync(IsSystemRoleKey);
            }
        }

        // Backward compatibility helper methods
        public async Task<bool> IsUserLoggedIn()
        {
            return await LoadSessionAsync();
        }

        public async Task<string> GetUserID()
        {
            if (string.IsNullOrEmpty(UserID) && _sessionManager != null)
            {
                UserID = await _sessionManager.GetDataAsync(UserIDKey) ?? string.Empty;
            }
            return UserID;
        }

        public async Task<string> GetUserName()
        {
            if (string.IsNullOrEmpty(UserName) && _sessionManager != null)
            {
                UserName = await _sessionManager.GetDataAsync(UserNameKey) ?? string.Empty;
            }
            return UserName;
        }

        public async Task<string> GetUserEmail()
        {
            if (string.IsNullOrEmpty(UserEmail) && _sessionManager != null)
            {
                UserEmail = await _sessionManager.GetDataAsync(UserEmailKey) ?? string.Empty;
            }
            return UserEmail;
        }

        public async Task<string> GetRoleName()
        {
            if (string.IsNullOrEmpty(RoleName) && _sessionManager != null)
            {
                RoleName = await _sessionManager.GetDataAsync(RoleNameKey) ?? string.Empty;
            }
            return RoleName;
        }

        public async Task UpdateRoleNameAsync(string? roleName)
        {
            roleName ??= string.Empty;
            if (string.IsNullOrWhiteSpace(roleName) || roleName == RoleName)
            {
                return;
            }
            RoleName = roleName;
            if (_sessionManager != null)
            {
                await _sessionManager.SetDataAsync(RoleNameKey, roleName);
            }
        }

        public async Task<string> GetDeviceToken()
        {
            if (string.IsNullOrEmpty(DeviceToken) && _sessionManager != null)
            {
                DeviceToken = await _sessionManager.GetDataAsync(DeviceTokenKey) ?? string.Empty;
            }
            return DeviceToken;
        }

        public async Task<List<string>> GetPrivileges()
        {
            if ((Privileges == null || Privileges.Count == 0) && _sessionManager != null)
            {
                Privileges = await _sessionManager.GetDataListAsync(PrivilegesKey) ?? new List<string>();
            }
            return Privileges ?? new List<string>();
        }
    }
}
