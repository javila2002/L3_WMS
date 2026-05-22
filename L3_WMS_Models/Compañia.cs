using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    //TODO: CAMBIAR EL NOMBRE DEL ARCHIVO PARA QUITAR EL CARACTER "Ñ"
    public class Compania:Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override String? EnitityType { get; set; } = "COMPAÑIA"!;

        public TipoCompania TipoCompania { get; set; } = TipoCompania.Cliente;

        

    }

    public enum TipoCompania
    {
        Cliente = 1,
        Proveedor = 2,
        Transportista = 3,
        Filiales = 4,
        Otro = 5
    }
}
