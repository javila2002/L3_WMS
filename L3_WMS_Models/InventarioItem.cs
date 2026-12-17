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
    public class InventarioItem : Entity, IAlmacenable
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;
        [NotMapped]
        public override String? EnitityType { get; set; } = "INVENTARIOITEM"!;

        [NotMapped]
        public string Almacenable { get; set; } = "INVENTARIOITEM";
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
        public int? IdentificadorId { get; set; }
        [ForeignKey("IdentificadorId")]
        public Identificador? Identificador{ get; set; }
      
        public int? EspacioId { get; set; }
        [ForeignKey("EspacioId")]
        public Espacio? Espacio { get; set; }

        [NotMapped]
        public int? TransaccionEntradaId { get; set; }
        [NotMapped]
        public int? TarjaPadreId { get; set; }
        [NotMapped]
        public string? TarjaPadre { get; set; }
      

      

    }
}
