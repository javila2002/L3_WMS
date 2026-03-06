using L3_WMS_API.DBContext;
using L3_WMS_Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace L3_WMS_API.Controllers.SharedFunctions
{
    public static class RolePrivilegeFunctions
    {
        public static async Task<List<RolePrivilege>> GetPrivilegesByRoleID(L3_WMSDBContext context, int? roleId)
        {
            //return an empty list if roleId is null or nothing is found
            List<RolePrivilege> privilegesByRole = [];
            if (roleId != null)
            {
                privilegesByRole =
                    await context.RolePrivileges
                    .Where(rp => rp.RoleId == roleId)
                    .Include(rp => rp.Privilege) //Load also the reference of each privilege
                    .ToListAsync();
            }

            return privilegesByRole;
        }
    }
}
