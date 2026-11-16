using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class Privilege : Entity
    {
        //Id int
        //Nombre               string
        //Description          string
        //Acceder              bool
        //Crear                bool
        //Actualzar            bool
        //Borrar               bool

        [Key]
        public override int? Id { get; set; } = null!;

        public override String? EnitityType { get; set; } = "PRIVILEGE"!;

        public override string Nombre { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ModuleName { get; set; } = string.Empty;
        [MaxLength(100)]
        public string PrivilegeName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public ModuleType ModuleType { get; set; } = ModuleType.Catalogo;
        public bool CanExecute { get; set; } = false;
        public bool CanCreate { get; set; } = false;
        public bool CanDelete { get; set; } = false;
        public bool CanModify { get; set; } = false;

        ////Foreing Key
        //public int RoleId { get; set; }
        //// Navigation Reference - Required to make the relationship
        //public Role Role { get; set; } = null!;

        // Mavigation Property
        public List<Role> Roles { get; set; } = [];
    }

    public enum ModuleType
    {
        Proceso = 0,
        Catalogo = 1,
        NavMenu = 2
    }
}
