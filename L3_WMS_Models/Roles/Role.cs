using L3_WMS_Models.Helper;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Role : Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override string? EnitityType { get; set; } = "ROL"!;

        public string Name { get; set; } = string.Empty;

        public override string Nombre
        {
            get => Name;
            set => Name = value;
        }

        // System Roles are basic configuration and should not be erased or changed.
        public bool SystemRole { get; set; } = false;

        // Navigation Properties
        public List<Privilege> Privileges { get; set; } = new List<Privilege>();
    }
}
