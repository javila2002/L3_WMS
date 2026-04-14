using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using L3_WMS_Models.Helper;

namespace L3_WMS_Models
{
    public class Estancia : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override String? EnitityType { get; set; } = "ESTANCIA"!;

        public int InventoryId { get; set; }
        public InventarioItem? InventoryItem { get; set; }

        public DateTime FechaEgreso { get; set; }

        [Required(ErrorMessage = "La fecha de ingreso es obligatoria.")]
        [NotPastDate]
        public DateTime FechaIngreso { get; set; } = DateTime.Now;

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Cantidad en la unidad de medida de embalaje")]
        public int Cantidad { get; set; }

        [Required]
        [Range(typeof(decimal), "0.01", "79228162514264337593543950335", ErrorMessage = "Ingresa el Peso del producto a almacenar")]
        public decimal Peso { get; set; }

        public int Tiempo { get; set; }
        
        public int? EstadoId { get; set; } = null!;
        public ItemEstado? Estado { get; set; }
        [Required(ErrorMessage = "Agrega algun comentario al respecto de la mercancia")]
        public string Comentario { get; set; }
    }
}
