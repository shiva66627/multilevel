using System;
using System.Collections.Generic;
using System.Text;
namespace Multilevel_inheritance

{
    internal class PartTimeEmploy:Manager
    {
        
        public override void Display()
        {
            Console.WriteLine("------------------------------");
         base.Display();

            Console.WriteLine("salary of part time employ will be based on time he worked in the office");
        }
    }
}
