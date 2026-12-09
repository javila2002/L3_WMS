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

        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        public override string Nombre
        {
            get => Name;
            set => Name = value;
        }

        [NotMapped]
        public string PrivilegeName
        {
            get => Name;
            set => Name = value;
        }

        [MaxLength(100)]
        public ModuleName ModuleName { get; set; } = ModuleName.Inventario;
        public ModuleType ModuleType { get; set; } = ModuleType.Catalogo;

        [MaxLength(100)]
        public string Description { get; set; } = string.Empty;
        public bool CanExecute { get; set; } = false;
        public bool CanCreate { get; set; } = false;
        public bool CanDelete { get; set; } = false;
        public bool CanModify { get; set; } = false;

        // Foreign Key to Role (1-to-many relationship)
        public int? RoleId { get; set; }
    }

        public ModuleType ModuleType { get; set; } = ModuleType.Catalogo;
        public bool CanExecute { get; set; } = false;
        public bool CanCreate { get; set; } = false;
        public bool CanDelete { get; set; } = false;
        public bool CanModify { get; set; } = false;

        ////Foreing Key
        //public int RoleId { get; set; }
        //// Navigation Reference - Required to make the relationship
        //public Role Role { get; set; } = null!;

    public enum ModuleName
    {
        Usuarios = 0,
        Roles = 1,
        Productos = 2,
        Inventario = 3,
        Almacenes = 4,
        Embalajes = 5,
        Estados = 6,
        Tarjas = 7,
        Transportistas = 8,
        Areas = 9,
        Companias = 10,
        Bahias = 11,
        Racks = 12,
        Operadores = 13,
        Vehiculos = 14,
        NavMenu = 15
    }

    public enum ModuleType
    {
        Proceso = 0,
        Catalogo = 1,
        NavMenu = 2
    }
}
