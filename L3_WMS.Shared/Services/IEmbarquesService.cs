using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IEmbarquesService : IServiceable<Embarque>
    {
        public new string? Version { get; }

        Task<List<Embarque>> GetConExistenciaAsync();
    }
}