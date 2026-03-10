using L3_WMS.Shared.Services;
using L3_WMS_Models;
using System.Threading.Tasks;

namespace L3_WMS.Web.Services
{
    public class RoleManagementService:IRoleManagementService
    {
        private readonly HttpClient _http;
        private Uri fullUri = null!;
        public string Version => "";

        public RoleManagementService(IHttpClientFactory factory)
        {
            _http = factory.CreateClient("L3_WMS");

        }

        //public async Task<List<Role>> GetAllRecordsAsync()
        //{
        //    List<Role> myList = new List<Role>();
        //    myList.Add(
        //        new Role()
        //        {
        //            Id = 1,
        //            Name = "TestRole",
        //            SystemRole = false
        //        });

        //    await Task.Delay(1);
        //    return myList;
        //}

        public async Task<List<Role>> GetAllRecordsAsync()
        {

            Uri fullUri = new Uri(_http.BaseAddress!, $"api/Roles");
            List<Role> response = await _http.GetFromJsonAsync<List<Role>>(fullUri);


            if (response != null)
            {
                return response!;
            }
            else
            {
                return null!;
            }

        }

        public Task<Role?> SaveRecordAsync(Role ITem)
        {
            throw new NotImplementedException();
        }
    }

    //public class Test
    //{
    //    public async Task start()
    //    {
    //        RoleManagementService t = new();

    //        var R = await t.GetAllRecordsAsync();
    //    }
    //}
}
