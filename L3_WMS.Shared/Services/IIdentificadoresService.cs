using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IIdentificadoresService : IServiceable<Identificador>
    {
        public new string? Version { get; }
        Task<List<Identificador>> GetConExistenciaAsync();
    }
}