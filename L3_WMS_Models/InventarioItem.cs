    using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
   // [ValidatableType]
    public class InventarioItem : Entity, IAlmacenable ,IIdentificable, IItemizable
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;
        [NotMapped]
        public override String? EnitityType { get; set; } = "INVENTARIOITEM"!;


        public string ItemizableType { get; set; } = "INVENTARIOITEM";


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
      
        public int? LocalizacionId { get; set; }
        [ForeignKey("LocalizacionId")]
        public Localizacion? Localizacion { get; set; }

        //[NotMapped]
        //public int? TransaccionEntradaId { get; set; }

        public int? CargoItemId { get; set; }
        [JsonIgnore]
        public CargoItem? CargoItem { get; set; }

        public int? TarjaId { get; set; }
        public Tarja? Tarja { get; set; }

        public ICollection<InventarioItemTransaction> Transacciones { get; set; } = new List<InventarioItemTransaction>();

        [NotMapped]
        public int? TransaccionEntradaId { get; set; }

    }
}
