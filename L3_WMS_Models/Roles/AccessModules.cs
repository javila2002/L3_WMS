using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models.Roles
{
    public class AccessModules
    {
        //Id int
        //Nombre               string
        //Description          string
        //Acceder               bool
        //Crear                    bool
        //Actualzar             bool
        //Borrar                  bool
        //Tipo                     enum [catalogo | funcion]

        [Key]
        public int? Id { get; set; } = null!;

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public bool Create { get; set; } = false;
        public bool Read { get; set; } = false ;
        public bool Update { get; set; } = false;
        public bool Delete { get; set; } = false;
        
        public ModuleType ModuleType{ get; set; } = ModuleType.Catalog;

        //Foreing Key - This Key comes from Role Model
        public int RoleId { get; set; }
        // Navigation Reference - Required to make the relationship
        public Role Role { get; set; } = null!;
    }

    public enum ModuleType
    {
        Catalog,
        Function
    }
}
