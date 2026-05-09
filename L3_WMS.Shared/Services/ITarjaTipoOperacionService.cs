using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ITarjaTipoOperacionService : IServiceable<TarjaTipoOperacion>
    {
        public new string? Version { get; }
    }
}