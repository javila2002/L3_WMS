using L3_WMS_Models;
using L3_WMS_Models.Helper;

namespace L3_WMS.Shared.Services
{
    public interface IServiceable<T>
    {
        public Task<List<T>> GetAllRecordsAsync();
        public Task<PagedResult<T>> GetAllRecordsAsyncPaged(int pageNumber, int pageSize, GridFilter? filter = null,
            GridSort? sort = null);
        public Task<T?> SaveRecordAsync(T ITem);

        public Task<bool> UpdateRecordAsync(T ITem);


        public String Version { get; }
    }
}
