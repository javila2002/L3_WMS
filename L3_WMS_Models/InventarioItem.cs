using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
   // [ValidatableType]
    public class InventarioItem : Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;
        [NotMapped]
        public override String? EnitityType { get; set; } = "INVENTARIOITEM"!;
        public int? ProductoId { get; set; } = null!;
        [Required(ErrorMessage = "Selecciona el producto a almacenar")]
        public Producto? Producto { get; set; }
        public int? ClasificacionId { get; set; } = null!;
        [Required(ErrorMessage = "Selecciona la clasificación del producto")]
        public Clasificacion? Clasificacion { get; set; }
        public int? CompaniaId { get; set; } = null!;
        [Required(ErrorMessage = "Selecciona el cliente dueño del producto")]
        public Compania? Compania { get; set; }
        
        [ValidateComplexType]
        public Estancia? Estancia { get; set; }
        [ValidateComplexType]
        public Identificador? Identificador{ get; set; }
        [ValidateComplexType]
        public Localizacion? Localizacion { get; set; }
      

        //public InventarioItemSkeleton ToSkeleton()
        //{
        //    return new InventarioItemSkeleton
        //    {
        //        Id = this.Id,
        //        Nombre = this.Nombre,
        //        ProductoId = Producto?.Id,
        //        ClasificacionId = this.ClasificacionId,
        //        CompaniaId = this.CompaniaId
        //    };
        //}


    }
}
