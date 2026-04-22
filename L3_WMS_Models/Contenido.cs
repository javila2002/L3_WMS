using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Contenido : Entity
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "CONTENIDO";

        public List<Volumen> Volumenes { get; set; } = new();

        public ItemEstado EstadoMercancia { get; set; }


    }
}