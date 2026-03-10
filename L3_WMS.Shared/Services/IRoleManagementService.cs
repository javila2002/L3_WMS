using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IRoleManagementService: IServiceable<Role>
    {
        public Task<List<Privilege>> GetAllPrivilegesAsync();
    }
}
