using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Services
{
    public interface ISessionManager
    {
        public Task<string?> GetDataAsync(string key);
        public Task SetDataAsync(string key, string content);
        public Task SetDataListAsync(string key, List<string> content);
        public Task<List<string>> GetDataListAsync(string key);
        public Task DeleteDataAsync(string key);
    }
}
