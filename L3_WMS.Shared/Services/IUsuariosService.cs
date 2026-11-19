using System.Threading.Tasks;
using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface IUsuariosService : IServiceable<Usuario>
    {
        public new string? Version { get; }
        public Task<Usuario?> GetUsuario(int? id);
    }
}
