using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class RolePrivilege
    {
        public int? Id { get; set; } = null;
        
        [JsonIgnore]
        //Foreign Key and Navigation
        public int RoleId { get; set; }
        [JsonIgnore]
        public Role Role { get; set; } = null!;

        //Foreign Key and Navigation
        public int PrivilegeId { get; set; }
        public Privilege Privilege { get; set; } = null!;
    }
}
