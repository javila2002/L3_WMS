using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IRoleService : IServiceable<Role>
    {
        public new string? Version { get; }
        public Task<Role?> GetByIdAsync(int id);
        public Task<bool> DeleteRecordAsync(string endpoint, int id);
    }
}

