namespace L3_WMS_Models
{
    public interface IItemizable
    {
        int? Id { get; set; }
        string Nombre { get; set; }

        string ItemizableType { get; set; }
    }
}
