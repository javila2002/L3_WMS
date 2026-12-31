using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Shared.Services
{
    public class TarjasSalidaGridService : IServiceable<Tarja>
    {
        private readonly ITarjasService _tarjas;

        public TarjasSalidaGridService(ITarjasService tarjas)
        {
            _tarjas = tarjas;
        }

        public async Task<List<Tarja>> GetAllRecordsAsync()
        {
            var page = await _tarjas.GetSalidasPagedAsync(1, 1000);
            return page.Data;
        }

        public Task<PagedResult<Tarja>> GetAllRecordsAsyncPaged(int pageNumber, int pageSize, GridFilter? filter = null, GridSort? sort = null)
            => _tarjas.GetSalidasPagedAsync(pageNumber, pageSize, filter, sort);

        public Task<Tarja?> SaveRecordAsync(Tarja ITem) => _tarjas.SaveRecordAsync(ITem);

        public Task<bool> UpdateRecordAsync(Tarja ITem) => _tarjas.UpdateRecordAsync(ITem);

        public string Version => _tarjas.Version;
    }
}
