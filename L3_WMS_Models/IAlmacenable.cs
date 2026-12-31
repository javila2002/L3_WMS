namespace L3_WMS_Models
{
    public interface IAlmacenable
    {
       public int? Id { get; set; }
       public string Nombre { get; set; }
       
        Localizacion Localizacion { get; set; }
    }
}
