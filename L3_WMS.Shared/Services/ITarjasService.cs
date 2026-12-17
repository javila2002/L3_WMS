using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ITarjasService : IServiceable<Tarja>
    {
        public new String? Version { get; }
        Task<Tarja?> GetByIdAsync(int id);
        Task<bool> AplicarAsync(int id, int? usuarioId);
    }


}