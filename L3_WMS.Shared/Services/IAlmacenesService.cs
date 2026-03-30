using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IAlmacenesService : IServiceable<Almacen>
    {
        public new String? Version { get; }
    }
}
