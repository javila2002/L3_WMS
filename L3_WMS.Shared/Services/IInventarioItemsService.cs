using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IInventarioItemsService : IServiceable<InventarioItem>
    {
        public new String? Version { get; }
    }
}