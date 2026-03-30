using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class Embalaje:Entity
    {

        public override int? Id { get; set; } = null!;
        [Required(ErrorMessage = "Asigna un nombre al embalaje")]
        public override string Nombre { get; set; } = string.Empty;
        [Required(ErrorMessage = "Asigna un nombre corto al embalaje")]
        public String NombreCorto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Configura el peso maximo del embalaje de manejo interno")]
        public int PesoMaximo { get; set; }
        [Required(ErrorMessage = "Asigna las dimensiones (alto)")]
        public int Alto { get; set; }
        [Required(ErrorMessage = "Asigna las dimensiones (alto)")]
        public int Largo { get; set; }
        [Required(ErrorMessage = "Asigna las dimensiones (ancho)")]
        public int Ancho { get; set; }

        [NotMapped]
        public override String? EnitityType { get; set; } = "EMBALAJE"!;
    }
}
