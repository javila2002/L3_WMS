using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class RolePrivilege
    {
        public int Id { get; set; }
        
        //Foreign Key and Navigation
        public int RoleId { get; set; }
        public Role Role { get; set; } = new();

        //Foreign Key and Navigation
        public int PrivilegeId { get; set; }
        public Privilege Privilege { get; set; } = new();
    }
}
