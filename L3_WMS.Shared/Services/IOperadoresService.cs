using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IOperadoresService : IServiceable<Operador>
    {
        public new string? Version { get; }
    }
}