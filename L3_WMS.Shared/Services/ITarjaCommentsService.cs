using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ITarjaCommentsService : IServiceable<TarjaComments>
    {
        public new string? Version { get; }

        Task<List<TarjaComments>> GetByTarjaIdAsync(int tarjaId);

        Task<TarjaComments?> GetByIdAsync(int id);

        Task<bool> DeleteRecordAsync(int id);
    }
}
