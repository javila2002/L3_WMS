namespace L3_WMS.Shared.Services
{
    public interface IServiceable<T>
    {
        // NOTA: Todas las funciones que se vayan a utilizar como async
        // deben tener esa terminación para claridad de uso
        public Task<List<T>> GetAllRecordsAsync();
        public Task<T?> SaveRecordAsync(T ITem);
        public String Version { get; }
    }
}
