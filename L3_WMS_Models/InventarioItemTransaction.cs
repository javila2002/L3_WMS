using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class InventarioItemTransaction : Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override string? EnitityType { get; set; } = "TRANSACTION"!;

        public override string Nombre { get; set; } = string.Empty;

        public DateTime FechaTransaccion { get; set; } = DateTime.Now;

        public TransactionMovimiento Movimiento { get; set; } = TransactionMovimiento.Entrada;

        public TransactionOrigen Origen { get; set; } = TransactionOrigen.Manual;

        public int Cantidad { get; set; }

        public int? InventarioItemId { get; set; }
        [JsonIgnore]
        public InventarioItem? InventarioItem { get; set; }

        public int? TarjaId { get; set; }
        public Tarja? Tarja { get; set; }

        public string? Observaciones { get; set; }

        public DateTime CreadaFecha { get; set; } = DateTime.Now;

        public int? CreadaPorId { get; set; }
        [JsonIgnore]
        public Usuario? CreadaPor { get; set; }
    }

    public enum TransactionMovimiento
    {
        Entrada,
        Salida,
        Ajuste
    }

    public enum TransactionOrigen
    {
        Manual,
        Tarja
    }
}
