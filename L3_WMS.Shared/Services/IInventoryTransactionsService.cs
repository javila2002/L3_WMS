using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IInventoryTransactionsService
    {
        Task<InventoryItemTransaction?> SaveTransactionAsync(InventoryItemTransaction transaction);
    }
}
