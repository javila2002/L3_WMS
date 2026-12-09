using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class Identificador :Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;
        public InventarioItem? InventoryItem { get; set; }


        [NotMapped]
        public override String? EnitityType { get; set; } = "IDENTIFICADOR"!;

        [Required(ErrorMessage = "Codigo del embajale requerido")]
        public string Codigo { get; set; } = string.Empty;
        [Required(ErrorMessage = "Embalaje requerido")]

        public int? EmbalajeId { get; set; } = null!;
        public Embalaje? Embalaje { get; set; }

        public string Embarque { get; set; } = string.Empty;

        public string Lote { get; set; } = string.Empty;

        public float Peso { get; set; }


        //#region "Utilizaremos esta defnicion del padre para el CARGOITEM Parent ,eventualmente cambiaremos el InventoryITem Tmabien"
            


        //public int ParentId { get; set; }

        //private string parentName = string.Empty;
        //public string ParentName
        //{
        //    get => Parent?.EnitityType ?? parentName;
        //    set => parentName = value;
        //}

        //[NotMapped]
        //public Entity? Parent { get; set; }

        //#endregion
    }
}
