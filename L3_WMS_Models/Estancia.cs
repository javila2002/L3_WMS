using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{


    public class Estancia:Entity
    {

        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override String? EnitityType { get; set; } = "ESTANCIA"!;

        public int InventoryId { get; set; }
        public InventarioItem? InventoryItem { get; set; } 

        public DateTime FechaEgreso { get; set; }
        public DateTime FechaIngreso { get; set; }
        public int Cantidad { get; set; }
        public int Peso { get; set; }
        public int Tiempo { get; set; }
        public EstadoInventoryItem Estado { get; set; }
        public string Comentario { get; set; }
    }

    public enum EstadoInventoryItem
    {
        Disponible,
        EnTransito,
        Reservado,
        Dañado,
        Desconocido
    }

}
