using L3_WMS.Shared.Components.Helpers;
using L3_WMS.Shared.Services;
using L3_WMS.Web.Services.Helper;
using L3_WMS_Models;
using System.Net.Http;
using System.Text;

using L3_WMS_Models.Helper;

namespace L3_WMS.Web.Services
{
    public class RoleManagementService : IRoleManagementService
    {
        private readonly HttpClient _http;
        private Uri fullUri = null!;



        public RoleManagementService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");

        }

        public async Task<List<Role>> GetAllRecordsAsync()
        {

            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Roles");
            var response = await _http.GetFromJsonAsync<List<Role>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }


            //List<Role> myList = new List<Role>();
            //myList.Add(
            //    new Role()
            //    {
            //        Id = 1,
            //        Name = "TestRole",
            //        SystemRole = false
            //    });

            //await Task.Delay(1);
            //return myList;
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

        public async Task<List<Privilege>> GetAllPrivilegesAsync()
        {
            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Privileges");
            var response = await _http.GetFromJsonAsync<List<Privilege>>(fullUri);
            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }
        }

        public async Task<int?> SaveNewRoleAsync(Role newRole, List<int?> privilegesIDs)
        {
            // We first create the new role
            int? newRoleID = null;
            Uri roleUri = new Uri(_http.BaseAddress!, $"api/Roles");
            var response = await _http.PostAsJsonAsync(roleUri, newRole);
            if (response.IsSuccessStatusCode)
            {
                Role? newRoleCreated = await response.Content.ReadFromJsonAsync<Role>();
                if (newRoleCreated != null)
                {
                    foreach (var pID in privilegesIDs)
                    {
                        Uri privilegeUri = new Uri(_http.BaseAddress!, $"api/Roles/{newRoleCreated.Id}/AddPrivilegeWithId/{pID}");
                        try
                        {
                            var putResponse = await _http.PutAsync(privilegeUri, null);
                        }
                        catch (Exception ex) 
                        {
                            //we do nothing for the moment, we have to try to add all roles
                        }
                    }
                    newRoleID = newRoleCreated.Id;
                }
            }
            
            return newRoleID;     
        }

        public async Task<bool> UpdateRoleAsync(Role? updatedRole)
        {
            if (updatedRole != null)
            {
                Uri roleUri = new Uri(_http.BaseAddress!, $"api/Roles/{updatedRole.Id}");
                var response = await _http.PutAsJsonAsync(roleUri, updatedRole);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> AddPrivilegeToRole(int? roleId, int? privilegeId)
        {
            if (roleId != null && privilegeId != null)
            {
                Uri roleUri = new Uri(_http.BaseAddress!, $"api/Roles/{roleId}/AddPrivilegeWithId/{privilegeId}");
                var response = await _http.PutAsJsonAsync(roleUri, "");
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> RemovePrivilegeFromRole(int? roleId, int? privilegeId)
        {
            if (roleId != null && privilegeId != null)
            {
                Uri roleUri = new Uri(_http.BaseAddress!, $"api/Roles/{roleId}/DeletePrivilege/{privilegeId}");
                var response = await _http.DeleteAsync(roleUri);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<bool> DeleteRoleAsync(int? roleId)
        {
            if (roleId != null)
            {
                Uri roleUri = new Uri(_http.BaseAddress!, $"api/Roles/{roleId}");
                var response = await _http.DeleteAsync(roleUri);
                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
            }
            return false;
        }

        public Task<Role?> SaveRecordAsync(Role ITem)
        {
            throw new NotImplementedException();
        }


        public async Task<bool> UpdateRecordAsync(Role role)
        {
            return true;
        }


        public string Version
        {
            get
            {
                return "1.0.0";
            }
        }

        public class Test
        {
            //public async Task start()
            //{
            //    //RoleManagementService t = new();

            //    //var R = await t.GetAllRecordsAsync();
            //}
        }
    }
}
