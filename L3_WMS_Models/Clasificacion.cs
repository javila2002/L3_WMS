using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class Clasificacion :Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override String? EnitityType { get; set; } = "CLASIFICACION"!;


        [JsonIgnore]
        public  int? ProductoId { get; set; } = null!;
        [JsonIgnore]
        public Producto? Producto { get; set; } = null!;


    }
}
