using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Learning
{
    public class ReadonlyConstant
    {

        //Declare variables
        public const int a = 3;
        public readonly int k = 3;


        //Constructor
        public ReadonlyConstant()
        {
            k = 30;
        }

        //Methods
        public void TEST()
        {
            Console.WriteLine($"K value is {k}");
        }
    }
}
