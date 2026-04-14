using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public abstract class Entity
    {
        public abstract int? Id { get; set; }
        public abstract string Nombre { get; set; }
        public abstract string? EnitityType { get; set; }
      
       
    }
}
