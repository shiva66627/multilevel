using System;
using System.Collections.Generic;
using System.Text;

namespace Multilevel_inheritance
{
    internal class Manager:Employ
    {
        public override void Display()
        {
            Console.WriteLine("------------------------------");
            base.Display();

            Console.WriteLine("All employs salary will be decided by manager");
        }
        
    }
}
