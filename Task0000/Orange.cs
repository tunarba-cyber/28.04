using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task0000
{
    internal class Orange : Fruit
    {
        public int VitaminC { get; set; }
        public override void Taste()
        {
            Console.WriteLine("Orange tastes sweet and citrusy."); 
        }
    }
}
