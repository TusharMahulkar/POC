using System.Runtime.CompilerServices;

namespace Learning.Polymorphism
{
    public class Calculator
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Add(int a , int b, int c) 
        {
            return a + b + c; 
        }

        public double Add(double a, double b)
        {           
            return a + b;
        }

    }


    public class testaa
    {
        private testaa()
        {
            
        }
    }
}
