using System.Collections.Generic;
using System.Threading.Tasks;
using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IRoleManagementService : IRoleService
    {
        public Task<List<Privilege>> GetAllPrivilegesAsync();
        public Task<int?> SaveNewRoleAsync(Role newRole, List<int?> privilegesIDs);
        public Task<bool> DeleteRoleAsync(int? roleId);
        public Task<bool> UpdateRoleAsync(Role? updatedRole);
        public Task<bool> AddPrivilegeToRole(int? roleId, int? privilegeId);
        public Task<bool> RemovePrivilegeFromRole(int? roleId, int? privilegeId);
    }
}
