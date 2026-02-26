using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace L3_WMS_Models
{
    public interface IPropertiable
    {
        IEnumerable<Propiedad> Propiedades { get; set; }
    }
}