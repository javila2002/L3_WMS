using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Settings : Entity
    {
        public override int? Id { get; set; }

        [NotMapped]
        public override string Nombre
        {
            get => ParamName;
            set => ParamName = value;
        }

        [NotMapped]
        public override string? EnitityType { get; set; } = "SETTINGS";

        [Required(ErrorMessage = "Asigna el nombre del parámetro")]
        public string ParamName { get; set; } = string.Empty;

        public string Value { get; set; } = string.Empty;

        public SettingType Type { get; set; } = SettingType.Texto;

        public string Default { get; set; } = string.Empty;

        public SettingFamily Family { get; set; } = SettingFamily.Almacen;
    }

    public enum SettingType
    {
        Texto,
        Int,
        Date,
        Boolean
    }

    public enum SettingFamily
    {
        Almacen,
        Transportistas,
        Inventarios,
        Tarjas
    }
}

