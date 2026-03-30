using L3_WMS_Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Services
{
    public interface IItemEstadoService : IServiceable<ItemEstado>
    {
                public new String? Version { get; }
      
    }
}
