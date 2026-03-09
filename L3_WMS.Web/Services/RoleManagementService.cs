using L3_WMS.Shared.Services;
using L3_WMS_Models;
using System.Threading.Tasks;

namespace L3_WMS.Web.Services
{
    public class RoleManagementService:IRoleManagementService
    {
        public string Version => "";

        public async Task<List<Role>> GetAllRecordsAsync()
        {
            List<Role> myList = new List<Role>();
            myList.Add(
                new Role()
                {
                    Id = 1,
                    Name = "TestRole",
                    SystemRole = false
                });

            await Task.Delay(1);
            return myList;
        }

        public Task<Role?> SaveRecordAsync(Role ITem)
        {
            throw new NotImplementedException();
        }
    }

    public class Test
    {
        public async Task start()
        {
            RoleManagementService t = new();

            var R = await t.GetAllRecordsAsync();
        }
    }
}
