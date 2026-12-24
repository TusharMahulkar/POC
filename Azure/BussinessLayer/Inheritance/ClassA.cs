using System;

namespace BussinessLayer.Inheritance
{

    //Multilevel Inheritance    
    public class ClassA
    {
        internal int age { get; set; }
    }

    public class ClassB  :ClassA
    {
        public ClassB()
        {
            this.age = 1;
        }
    }

    public class ClassC 
    {

        ClassA cObj = new ClassA();


        public ClassC()
        {
            cObj.age = 1;
        }
    }
}
