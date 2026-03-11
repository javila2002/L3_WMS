using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IRoleManagementService: IServiceable<Role>
    {
        public Task<List<Privilege>> GetAllPrivilegesAsync();
        public Task<int?> SaveNewRoleAsync(Role newRole, List<int?> privilegesIDs);
        public Task<bool> DeleteRole(int? roleId);
    }
}
