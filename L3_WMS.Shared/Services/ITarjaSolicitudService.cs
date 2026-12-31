using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ITarjaSolicitudService : IServiceable<TarjaSolicitud>
    {
        public new string? Version { get; }
        Task<TarjaSolicitud?> GetByIdAsync(int id);
        Task<bool> EnviarAsync(int id);
        Task<TarjaSolicitud?> GenerarAsync(int id, int? usuarioId);
        Task SincronizarAsync();
    }
}
