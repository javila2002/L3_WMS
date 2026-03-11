namespace L3_WMS_Models
{
    public class Producto : Entity , IPropertiable , IValuable
    {
            public override int? Id { get; set; } = null!;

            public String Nombre { get; set; } = string.Empty;

            public String NombreCorto { get; set; } = string.Empty;

            public virtual List<PropiedadInfo> Propiedades { get; set; } = null!;

            public virtual List<KeyValuePair<PropiedadInfo, Object>> Valores { get; set; } = null!;

    }
}