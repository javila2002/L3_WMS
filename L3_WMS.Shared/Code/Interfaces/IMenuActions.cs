using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Code.Interfaces
{
    public interface IMenuActions
    {
        public MenuActionsState GetState();
        public Task CreateAsync();
        public Task EditAsync();
        public Task DeleteAsync();
        public Task ApplyChangesAsync();
        public Task CancelAsync();
    }
}
