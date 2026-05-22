using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IEspaciosService : IServiceable<Espacio>
    {
        Task<List<Espacio>> GetDisponiblesAsync(int? almacenId = null);
        public new String? Version { get; }
    }
}