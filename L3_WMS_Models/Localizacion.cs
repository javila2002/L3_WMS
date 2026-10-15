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
    public class Localizacion : Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;
        public override string Nombre { get; set; } = string.Empty;


        [NotMapped]
        public override String? EnitityType { get; set; } = "LOCALIZACION"!;
        public InventarioItem? InventoryItem { get; set; }

        public int? AlmacenId { get; set; } = null!;
        public Almacen? Almacen { get; set; }
        public int? BahiaId { get; set; } = null!;
        public Bahia? Bahia { get; set; }
        public int? RackId { get; set; } = null!;
        public Rack? Rack { get; set; }


        //#region "Definición del padre puede ser un Inventory Item o un CargoItem "
        // public int ParentId { get; set; }

        // private string parentName = string.Empty;
        // public string ParentName
        // {
        //    get => Parent?.EnitityType ?? parentName;
        //    set => parentName = value;
        // }

        // [NotMapped]
        // [JsonIgnore]
        // public Entity? Parent { get; set; }
        //#endregion


       

    }
}
