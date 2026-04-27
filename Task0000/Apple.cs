using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task0000
{
    internal class Apple : Fruit
    {
        public int VitaminA { get; set; }
        public int VitaminB { get; set; }
        public override void Taste()
        {
            Console.WriteLine("Apple tastes sweet and slightly tart.");
        }
    }
}
