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
    public class Identificador :Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;


        [NotMapped]
        public override String? EnitityType { get; set; } = "IDENTIFICADOR"!;

        [Required(ErrorMessage = "Codigo del embajale requerido")]
        public string Codigo { get; set; } = string.Empty;
        [Required(ErrorMessage = "Embalaje requerido")]

        public int? EmbalajeId { get; set; } = null!;
        public Embalaje? Embalaje { get; set; }

        public Embarque? Embarque { get; set; } = null;
        public int? EmbarqueId { get; set; }

        public Lote? Lote { get; set; } = null;
        public int? LoteId { get; set; }


        public int ? CargoItemId { get; set; } = null;
        public CargoItem? CargoItem { get; set; } = null;
        public int? InventarioItemId { get; set; }
        public InventarioItem? InventarioItem { get; set; }

        public float Peso { get; set; }
    }
}
