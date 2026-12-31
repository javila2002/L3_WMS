using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class DeliveryContextInventarioItem:Entity
    {

        public override int? Id { get; set; } = null!;

        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "DELIVERY_CONTEXT_INVENTARIO_ITEM";







        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Cantidad en la unidad de medida de embalaje")]
        public int CantidadEntrega { get; set; }


        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Ingresa el peso neto del producto")]
        public float PesoNeto { get; set; }


        #region "parent references"
        public int? DeliveryContextLoteId { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public DeliveryContextLote? DeliveryContextLote { get; set; }
        #endregion



        public int? InventarioItemId { get; set; } = null;

        public InventarioItem? InventarioItem { get; set; } = null;


    }
}
