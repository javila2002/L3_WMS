
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace L3_WMS_Models
{
    public class Embarque : Entity
    {
        public override int? Id { get; set; } = null!;


        public  string IdEmbarque { get; set; } = string.Empty;

        public override string Nombre { get; set; } = string.Empty;

        [NotMapped]
        public override string? EnitityType { get; set; } = "EMBARQUE";

        public List<CargoItem> CargoItems { get; set; } = new();

        #region "El Padre ser o un Cargo o Eveluntalmente un InventaryItem" 
        public int ParentId { get; set; }

        private string parentName = string.Empty;
        public string ParentName
        {
            get => Parent?.EnitityType ?? parentName;
            set => parentName = value;
        }

        [NotMapped]
        public Entity? Parent { get; set; }

        public Identificador? Identificador { get; set; }
        public Localizacion? Localizacion { get; set; }

        #endregion




    }
}