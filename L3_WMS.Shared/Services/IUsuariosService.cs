using L3_WMS_Models;


namespace L3_WMS.Shared.Services
{
    public interface IUsuariosService: IServiceable<Usuario>
    {
        public Task<List<Usuario>> GetAllRecords();       
        public Task<Usuario?> SaveRecord(Usuario usuario);
        public new String? Version { get; }
    }
}
