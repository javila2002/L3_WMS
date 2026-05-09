using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class Localizacion : Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;


        [NotMapped]
        public override String? EnitityType { get; set; } = "LOCALIZACION"!;

        public int InventoryId { get; set; }
        public InventarioItem? InventoryItem { get; set; }

        public int? AlmacenId { get; set; } = null!;
        public Almacen? Almacen { get; set; }
        public int? BahiaId { get; set; } = null!;
        public Bahia? Bahia { get; set; }
        public int? RackId { get; set; } = null!;
        public Rack? Rack { get; set; }

        [NotMapped]
        public Espacio? Espacio { get; set; }



    }
}
