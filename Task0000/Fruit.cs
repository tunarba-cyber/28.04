using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task0000
{
    internal abstract class Fruit
    {
        public int Price { get; set; }
        public string Sort { get; set; }
        public virtual void Taste()
        {
            
        }
    }
}
