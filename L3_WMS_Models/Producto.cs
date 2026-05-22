using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Producto : Entity, IPropertiable //, IValuable
    {
        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override String? EnitityType { get; set; } = "PRODUCTO"!;

        [Required(ErrorMessage = "Asigna un nombre al producto")]
        public override String Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Asigna un nombre corto")]
        public String NombreCorto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Asigna la tarifa de almacenaje")]
        public decimal Tarifa { get; set; } = 0m;

        [Required(ErrorMessage = "Asigna un escenario de Facturacion")]
        public ProductoModoTarifa ProductoModoTarifa { get; set; } = ProductoModoTarifa.Diario;

        [Required(ErrorMessage = "Dias del Ciclo")]
        public int Dias { get; set; } = 30;


        [Required(ErrorMessage = "Asigna los ciclos de gracias")]
        public int Gracia { get; set; } = 30;

        public virtual List<Clasificacion>? Clasificaciones { get; set; } = new List<Clasificacion>()!;

        public virtual List<PropiedadInfo>? Propiedades { get; set; } = null!;

        public virtual List<PropiedadValue>? Valores { get; set; } = null!;

    }


    public enum ProductoModoTarifa{
        Diario = 0,    
        Ciclo = 1,
    }


    


}