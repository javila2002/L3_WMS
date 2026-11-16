using L3_WMS_Models;
using Microsoft.AspNetCore.Components.Forms;

namespace L3_WMS.Shared.Services
{
    public interface IInventoryBatchFileService
    {
        Task<InventoryBatchFile> UploadAsync(
            IBrowserFile file,
            InventoryBatchFile batch);

        Task<List<InventoryBatchFile>> GetAllAsync();

        Task<InventoryBatchFile?> GetByIdAsync(int id);

        Task ProcessAsync(int id);
    }
}
