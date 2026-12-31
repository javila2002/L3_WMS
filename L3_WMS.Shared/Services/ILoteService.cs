using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ILoteService : IServiceable<Lote>
    {
        Task<Lote?> GetByIdAsync(int id);

        Task<List<Lote>> GetConExistenciaAsync();
    }
}
