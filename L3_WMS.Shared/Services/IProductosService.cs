
using L3_WMS_Models;


namespace L3_WMS.Shared.Services
{
    public interface IProductosService : IServiceable<Producto>
    {
        public new String? Version { get; }
    }
}
