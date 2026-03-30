using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L3_WMS_Models
{
    public class PropiedadInfo
    {
        public int? Id { get; set; } = null!;
        public string? Name { get; set; } =  String.Empty;
        public PropertyType PropertyType { get; set; } = PropertyType.Texto;
        public string? Values { get; set; } = String.Empty;

        /*Navigators al padre*/
        public int? EntityId { get; set; } = null!;
        public string? EntityType { get; set; } = String.Empty;        
        public Entity Entity { get; set; } = null!;



    }



    public enum PropertyType
    {
        Texto, Numero, Fecha, SiNo

    }

}
