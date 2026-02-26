using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace L3_WMS_Models
{
    public class Producto : IPropertiable
    {
        public int Id
        {
            get => default;
            set
            {
            }
        }

        public int Decription
        {
            get => default;
            set
            {
            }
        }

        public IEnumerable<Propiedad> Propiedades { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        
    }
}