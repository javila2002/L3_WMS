using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class Rack:Entity
    {

        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override String? EnitityType { get; set; } = "RACK"!;

        public override string Nombre { get; set; } = string.Empty;

        [JsonIgnore]
        public int? BahiaId { get; set; }
        [JsonIgnore]
        public Bahia? Bahia { get; set; }
    }
}
