using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IVehiculosService : IServiceable<Vehiculo>
    {
        public new string? Version { get; }
    }
}