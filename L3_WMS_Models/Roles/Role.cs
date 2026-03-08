using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace L3_WMS_Models
{
    public class Role: Entity
    {
        //Role
        //------------
        //Id
        //Role
        //List<ModulosAutorizables>

        [Key]
        public override int? Id { get; set; } = null!;
        public string Name { get; set; } = string.Empty;
        
        //System Roles can't are basic configuration and should not be erased or changed.
        public bool SystemRole { get; set; } = false;

        // Mavigation Property
        public ICollection<RolePrivilege> RolePrivileges = new List<RolePrivilege>();
    }
}
