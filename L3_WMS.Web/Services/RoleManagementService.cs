using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class RoleManagementService : IRoleManagementService, IRoleService
    {
        private readonly HttpClient _http;

        public string Version => "1.0.0";

        public RoleManagementService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");
        }

        public async Task<List<Role>> GetAllRecordsAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Roles");
            var response = await _http.GetFromJsonAsync<List<Role>>(fullUri);
            return response ?? new List<Role>();
        }

        public async Task<PagedResult<Role>> GetAllRecordsAsyncPaged(
            int pageNumber,
            int pageSize,
            GridFilter? filter = null,
            GridSort? sort = null)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Roles/paged?pageNumber={pageNumber}&pageSize={pageSize}" +
                ServiceQueryHelper.BuildQuery(filter, sort));
            var response = await _http.GetFromJsonAsync<PagedResult<Role>>(fullUri);
            return response ?? new PagedResult<Role>();
        }

        public async Task<Role?> GetByIdAsync(int id)
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Roles/{id}");
            return await _http.GetFromJsonAsync<Role>(fullUri);
        }

        public async Task<List<Privilege>> GetAllPrivilegesAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, "api/Privileges");
            var response = await _http.GetFromJsonAsync<List<Privilege>>(fullUri);
            return response ?? new List<Privilege>();
        }

        public async Task<Role?> SaveRecordAsync(Role item)
        {
            if (item.Id == null || item.Id == 0)
            {
                // New role — POST
                Uri postUri = new Uri(_http.BaseAddress!, "api/Roles");
                var response = await _http.PostAsJsonAsync(postUri, item);
                response.EnsureSuccessStatusCode();
                return await response.Content.ReadFromJsonAsync<Role>();
            }
            else
            {
                // Existing role — PUT
                Uri putUri = new Uri(_http.BaseAddress!, $"api/Roles/{item.Id}");
                var response = await _http.PutAsJsonAsync(putUri, item);
                response.EnsureSuccessStatusCode();
                return item;
            }
        }

        public async Task<bool> UpdateRecordAsync(Role role)
        {
            return true;
        }

        public async Task<bool> DeleteRecordAsync(string endpoint, int id)
        {
            try
            {
                Uri deleteUri = new Uri(_http.BaseAddress!, $"api/{endpoint}/{id}");
                var response = await _http.DeleteAsync(deleteUri);
                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {
                return false;
            }
        }

        public async Task<bool> DeleteRoleAsync(int? roleId)
        {
            if (roleId != null && roleId > 0)
            {
                return await DeleteRecordAsync("Roles", roleId.Value);
            }
            return false;
        }

        public async Task<int?> SaveNewRoleAsync(Role newRole, List<int?> privilegesIDs)
        {
            var saved = await SaveRecordAsync(newRole);
            return saved?.Id;
        }

        public async Task<bool> UpdateRoleAsync(Role? updatedRole)
        {
            if (updatedRole != null)
            {
                var saved = await SaveRecordAsync(updatedRole);
                return saved != null;
            }
            return false;
        }

        public async Task<bool> AddPrivilegeToRole(int? roleId, int? privilegeId)
        {
            return true;
        }

        public async Task<bool> RemovePrivilegeFromRole(int? roleId, int? privilegeId)
        {
            return true;
        }
    }
}
