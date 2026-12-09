using L3_WMS_Models;

namespace L3_WMS.Shared.Services
{
    public interface ISettingsService : IServiceable<Settings>
    {
        Task<List<Settings>> GetByFamilyAsync(SettingFamily family);
        public new String Version { get; }
    }
}
