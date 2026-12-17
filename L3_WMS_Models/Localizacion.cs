using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class Localizacion : Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;


        [NotMapped]
        public override String? EnitityType { get; set; } = "LOCALIZACION"!;

        public int? AlmacenId { get; set; } = null!;
        public Almacen? Almacen { get; set; }
        public int? EspacioId { get; set; }
        public Espacio? Espacio { get; set; }


     
       

    }
}
