using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace L3_WMS_Models
{
    public class Almacen : Entity
    {

        public override int? Id { get; set; } = null!;
        [Required(ErrorMessage = "Asigna un nombre al almacén")]
        public override string Nombre { get; set; } = string.Empty;

        // Subcatálogo: Compañía
        [Range(1, int.MaxValue, ErrorMessage = "Compañia a la que pertenece el almacén requerido")]
        public int? CompaniaId { get; set; } = null!;
        public Compania? Compania { get; set; }


        [NotMapped]
        public override String? EnitityType { get; set; } = "ALMACEN"!;
        [Required(ErrorMessage = "Asigna la ubicacion del almacén")]
        public string Ubicacion { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Asigna la capacidad en toneladas para el Almacén")]
        public int Capacidad { get; set; }

        
        public List<Bahia>? Bahias { get; set; } = new List<Bahia>()!;



    }
}
