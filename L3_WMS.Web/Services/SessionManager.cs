using L3_WMS.Shared.Services;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Text;

namespace L3_WMS.Web.Services
{
    public class SessionManager : ISessionManager
    {
        private ProtectedLocalStorage localStorage;

        public SessionManager(ProtectedLocalStorage localStorage)
        {
            this.localStorage = localStorage;
        }

        /// <summary>
        /// Returns saved value by key name as string
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<string?> GetDataAsync(string key)
        {
            var result = await localStorage.GetAsync<string>(key);
            return result.Success ? result.Value : null;
        }

        /// <summary>
        /// Saves string value with a defined key name
        /// </summary>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public async Task SetDataAsync(string key, string content)
        {
            await localStorage.SetAsync(key, content);
        }

        /// <summary>
        /// Saves list of string values. Values are saved as one string diving each value by a semicolon (;).
        /// </summary>
        /// <param name="key"></param>
        /// <param name="content"></param>
        /// <returns></returns>
        public async Task SetDataListAsync(string key, List<string> content)
        {
            string result = String.Join(";", content);
            await localStorage.SetAsync(key, result);
        }

        /// <summary>
        /// Returns saved values as a list of strings. 
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public async Task<List<string>> GetDataListAsync(string key)
        {
            var result = await localStorage.GetAsync<string>(key);
            List<string> data = new();
            if (result.Success && result.Value != null)
            {
                data = result.Value.Split(';').ToList();
            }
            return data;
        }

        public async Task DeleteDataAsync(string key)
        {
            await localStorage.DeleteAsync(key);
        }
    }
}
