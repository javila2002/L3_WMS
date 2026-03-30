using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Producto : Entity , IPropertiable //, IValuable
    {
            public override int? Id { get; set; } = null!;

            [NotMapped]
            public override String? EnitityType  { get; set; } = "PRODUCTO"!;

        [Required(ErrorMessage = "Asigna un nombre al prouducto")]
        public override String Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Asigna un nombre corto")]
        public String NombreCorto { get; set; } = string.Empty;


            public virtual List<Clasificacion>? Clasificaciones { get; set; } = new List<Clasificacion>()!;


        public virtual List<PropiedadInfo>? Propiedades { get; set; } = null!;

            public virtual List<PropiedadValue>? Valores { get; set; } = null!;

    }
}