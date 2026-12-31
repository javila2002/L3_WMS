using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IDeliveryContextService : IServiceable<DeliveryContext>
    {
        Task<DeliveryContext?> GetByIdAsync(int id);
    }
}
