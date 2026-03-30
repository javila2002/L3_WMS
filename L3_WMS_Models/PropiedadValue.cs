using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class PropiedadValue
    {
        public int? Id { get; set; } = null!;

        /*Navigators a la propiedad*/
        public int PropiedadInfoId { get; set; }
        public PropiedadInfo? PropiedadInfo { get; set; } = null!;
        
        public String? Valor { get; set; } = String.Empty;

        /*Navigators al padre*/
        public int? EntityId { get; set; } = null!;
        public Entity Entity { get; set; } = null!;


    }
}
