using L3_WMS_Models.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace L3_WMS_Models
{
    public class Role : Entity
    {
        //Role
        //------------
        //Id
        //Role
        //List<ModulosAutorizables>

        [Key]
        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override String? EnitityType { get; set; } = "ROL"!;

        public string Name { get; set; } = string.Empty;

        public override string Nombre { get; set; } = string.Empty;

        //System Roles can't are basic configuration and should not be erased or changed.
        public bool SystemRole { get; set; } = false;

        // Mavigation Property
        public List<Privilege> Privileges { get; } =  [];
    }
}
