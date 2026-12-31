using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Shared.Services
{
    public interface ITarjasService : IServiceable<Tarja>
    {
        public new String? Version { get; }
        Task<Tarja?> GetByIdAsync(int id);
        Task<bool> AplicarAsync(int id, int? usuarioId);
        Task<PagedResult<Tarja>> GetSalidasPagedAsync(int pageNumber, int pageSize, GridFilter? filter = null, GridSort? sort = null);
    }


}