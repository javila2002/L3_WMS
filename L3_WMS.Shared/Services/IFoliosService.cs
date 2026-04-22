using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IFoliosService : IServiceable<Folio>
    {
        public new string? Version { get; }
    }
}
