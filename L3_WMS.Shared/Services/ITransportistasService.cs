using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ITransportistasService : IServiceable<Transportista>
    {
        public new string? Version { get; }
    }
}