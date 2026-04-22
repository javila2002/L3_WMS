using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS.Shared.Components.Helpers.AdvWrksListModelHelpers
{
    public class Compania
    {
        public int? Id { get; set; }    
        public string Nombre { get; set; } = string.Empty;
        public List<Operador> Operadores { get; set; } = new List<Operador>();
    }

    public class Operador
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public List<Maquinaria> Maquinarias { get; set; } = new List<Maquinaria>();
    }

    public class Maquinaria
    {
        public int? Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public DateTime FechaAdquisicion { get; set; } = DateTime.Now;
        public Estado Estado { get; set; } = Estado.Nuevo;
        public GoogleLocation Ubicacion { get; set; } = new GoogleLocation();

    }

    public enum Estado
    {
        Nuevo,
        Usado,
        EnMantenimiento,
        FueraDeServicio
    }

    public class GoogleLocation
    {
        public string Address { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
