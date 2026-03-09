using L3_WMS_Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Services
{
    public interface IAreasService : IServiceable<Area>
    {
        public new String? Version { get; }
      
    }
}
