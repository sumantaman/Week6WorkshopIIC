using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_2
{
    public class DelegateTask1
    {
        public delegate int Calculate(int a, int b);
        public static int Add(int a, int b)
        {
            return a + b;
        }
        public static int Substract(int a, int b) {

            return a - b;
                }


        public static void Main()
        {
            Calculate add;
            add = Add;

            Calculate sub  = Substract;

            Console.WriteLine(Add(1, 2));

        }
    }
}
