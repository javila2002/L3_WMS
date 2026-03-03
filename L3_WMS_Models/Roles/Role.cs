using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace L3_WMS_Models.Roles
{
    public class Role
    {
        //Role
        //------------
        //Id
        //Role
        //List<ModulosAutorizables>

        [Key]
        public int? Id { get; set; } = null!;
        public string Name { get; set; } = string.Empty;

        // Mavigation Property
        public ICollection<AccessModules> AccessModules = new List<AccessModules>();
    }
}
