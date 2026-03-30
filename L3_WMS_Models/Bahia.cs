using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class Bahia:Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override String? EnitityType { get; set; } = "BAHIA"!;
       
        [JsonIgnore]
        public int AlmacenId { get; set; }
        [JsonIgnore]
        public  Almacen? Almacen { get; set; }
        public List<Rack>? Racks { get; set; } = new List<Rack>()!;
    }
}
