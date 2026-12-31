using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public interface IIdentificable
    {

        int? Id { get; set; }
        string Nombre { get; set; }

        Identificador Identificador { get; set; }




    }
}
