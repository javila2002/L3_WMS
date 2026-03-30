using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IEmbalajesService : IServiceable<Embalaje>
    {
        public new String? Version { get; }
    }
}