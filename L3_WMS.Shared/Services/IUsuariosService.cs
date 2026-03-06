using L3_WMS_Models;


namespace L3_WMS.Shared.Services
{
    public interface IUsuariosService : IServiceable
    {
        public Task<List<Usuario>> GetAllRecords();
        public new String? Version { get; }
    }
}
