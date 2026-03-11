using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class PropiedadInfo
    {
        string? Name { get; set; }
        PropertyType PropertyType { get; set; }
        string? Values { get; set; }
    }



    public enum PropertyType
    {
        Texto, Numero, Fecha, SiNo

    }

}
