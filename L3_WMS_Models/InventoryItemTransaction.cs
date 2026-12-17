using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class InventoryItemTransaction : Entity
    {
        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override string? EnitityType { get; set; } = "INVENTORYITEMTRANSACTION"!;

        public override string Nombre { get; set; } = string.Empty;

        public int? InventarioItemId { get; set; }
        public InventarioItem? InventarioItem { get; set; }

        // Subcatálogo: Usuario que creó la transacción
        public int? CreadaPorId { get; set; } = null!;
        public Usuario? CreadaPor { get; set; }

        public DateTime CreadaFecha { get; set; } = DateTime.Now;

        public Movimiento Movimiento { get; set; } = Movimiento.Entrada;

        public Origen Origen { get; set; } = Origen.Manual;

        public int Cantidad { get; set; }

        public int? CargoItemId { get; set; }
        public int? TarjaId { get; set; }

        public string Observaciones { get; set; } = string.Empty;
    }

    public enum Movimiento
    {
        Entrada,
        Salida
    }

    public enum Origen
    {
        Manual,
        Importacion,
        Tarja
    }
}
