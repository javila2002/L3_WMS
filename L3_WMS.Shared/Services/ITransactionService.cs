using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ITransactionService
    {
        Task<List<InventarioItemTransaction>> GetAllRecordsAsync();

        Task<InventarioItemTransaction?> GetByIdAsync(int id);

        Task<InventarioItemTransaction?> SaveRecordAsync(InventarioItemTransaction item);

        Task<bool> DeleteRecordAsync(int id);
    }
}
