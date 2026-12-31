using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class CargoItem : Entity, IAlmacenable , IIdentificable, IItemizable
    {
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "CARGO_ITEM";

        public string ItemizableType { get; set; } = "CARGO_ITEM";

        #region "Implementacion de las interfaces , guarda el Id en BD con EF"
        public int? EstadoId { get; set; }
        public ItemEstado? Estado { get; set; }


        public int? LocalizacionId { get; set; }    
        public Localizacion? Localizacion { get; set; }
        
        public int? IdentificadorId { get; set; }
        public Identificador? Identificador { get; set; }




        public int? LoteId { get; set; }
        [JsonIgnore]
        public Lote? Lote { get; set; }
        #endregion

    }

}