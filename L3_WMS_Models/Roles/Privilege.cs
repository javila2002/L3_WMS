using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Privilege : Entity
    {
        [Key]
        public override int? Id { get; set; } = null!;

        [NotMapped]
        public override string? EnitityType { get; set; } = "PRIVILEGE"!;

     
        public override string Nombre
        { get;set;
        }

       
        [MaxLength(100)]
        public ModuleName ModuleName { get; set; } = ModuleName.Tarja_Entry;
        public ModuleType ModuleType { get; set; } = ModuleType.Catalogo;

        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        public bool CanExecute { get; set; } = false;
        public bool CanCreate { get; set; } = false;
        public bool CanDelete { get; set; } = false;
        public bool CanModify { get; set; } = false;
        public bool CanRead { get; set; } = false;


        public string Workflowstage { get; set; } = string.Empty;



        // Foreign Key to Role (1-to-many relationship)
        public int? RoleId { get; set; }
    }

    public enum ModuleName
    {
       Tarja_Entry = 0
    }

    public enum ModuleType
    {
        Proceso = 0,
        Catalogo = 1,
        NavMenu = 2
    }
}
