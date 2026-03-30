using L3_WMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Components.Helpers
{
    public class TrayFetchArgs : EventArgs
    {
        public object? value { get; set; }
        public String? nombre { get; set; }

        public Entity? entity { get; set; }
    }
}
