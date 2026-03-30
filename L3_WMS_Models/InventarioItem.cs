using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class InventarioItem : Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;
        [NotMapped]
        public override String? EnitityType { get; set; } = "INVENTARIOITEM"!;

        public Producto? Producto { get; set; }

        public Clasificacion? Clasificacion { get; set; } 

        public Estancia? Estancia { get; set; } 
        public Identificador? Identificador{ get; set; } 

        public Localizacion? Localizacion { get; set; } 
        public Compania? Cliente { get; set; }
    }
}
