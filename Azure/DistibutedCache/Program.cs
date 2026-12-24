using Learning.Polymorphism;

namespace Learning
{
    public class Program
    {
        public static async Task Main(string[] args)
        {

            ReadonlyConstant rc = new ReadonlyConstant();
            rc.TEST();



            #region What is Value Type VS Refrence Type?

            //Value Type  

            //  1) Variables that directly store their values are called value types.
            //  2) value type is stored on Stack
            // For Example:
            int a = 10;
            int b = a = 20;
            bool isSuccess = false;
            double val = 100.0;


            //Refrence Type 
            //  1) All objects are consider as Refrence Type
            //  2) Refrence type (object) stored on managed Heap 
            // For Example:
            Employee employee = new Employee();
            employee.UserId = 1;
            employee.userName = "test";

            #endregion

            #region What is Boxing and Unboxing?
            //boxing -- Converting the value type to refrence type.             
            Boxing(10);


            //UnBoxing -- Converting the refrence type to Value type
            object _obj = 100;
            UnBoxing(_obj);
            #endregion



            #region What is the Differene between Convert.ToString() vs .ToString()?

            string UserNamestr = "";
            try
            {
                Employee empObj = new Employee();

                UserNamestr = Convert.ToString(empObj.userName);
                //UserNamestr = empObj.userName.ToString();
            }
            catch (Exception ex)
            {
                throw;
            }

            Console.Clear();


            #endregion

            #region What is polymorphism?

            // Question :
            // What is polymorphism? OR
            // What are the four Pillar of Oops? (one of the pillar is polymorphism) OR
            // What is Compile Time or Run Time polymorphism?
            // What is Method Overloading / Method Overriding? 



            // Poly --> Many
            // Morphism -->Forms

            // Types of polymorphism?
            //  1)  Compile Time also called (Method Overloading) 
            //  2)  Run Time  also called (Method Overriding)


            Console.Clear();
            //Example of Method Overloading / Compile Time 

            Calculator calc = new Calculator();
            var result = calc.Add(10, 20, 30);

            var result1 = calc.Add(10, 20);



            Console.Clear();
            //Example of Method Overriding / Run Time 

            ITEmployee empMgr = new Manager();
            empMgr.Work();

            ITEmployee empHr = new HR();
            empHr.Work();

            ITEmployee empDev = new Developer();
            empDev.Work();




            #endregion

            #region What are the 4 pillars of OOPS?

            // OOPS --> Object Orinated Programing Language

            //What are the 4 Pillars are OOPS 
            // 1) Encapsulation   -- Data Hiding
            // 2) Abstraction     -- hiding complexity 
            // 3) Inheritance     -- Reusability  / Parent-Child Relation 
            // 4) Polymorphisum   -- Many Forms


            //Q: What is Encapsulation?
            // Answer  : 1) Binding or wrapping data into single unit (that represent entity) - like Variable/ Properties and Methods.
            //           2) protecting the data i.e. showing only necessary infomration. 

            // Example : Class is the example of Encapsulation.

            // Question : What to implement to achive the Encapsulation:
            // Answer   : By implementing the Access Modifier - (Private / Public / Protected - and others)

            Employee emp = new Employee();




            //Q: What is Abstraction?
            // Answer: Abstraction is the process of hiding unnecessary implementation details and
            //         exposing only essential functionality to the user.


            // How to achieve abstraction in C#?
            // Abstract classes
            // Interfaces



            #endregion

            #region What is Inheritance?
            // Parent-Child Relation.
            // It is the concepts of "Reusability"
            // Multilevel vs Multiple
            //Q : How to implement the Multiple inheritance?
            // By Using Interface

            #endregion

            #region What are the Access Modifier explain with purpose?

            // Public - Available everywhere.
            // Private - Within the class or Method.
            // Protected - Within the class and inherited class only.
            // Internal - only inside the assemblely or dll.

            #endregion


            #region What is Garbage Collector?

            // Other Question related to Garbage Collector.

            //Q : What is Managed code vs Unmanaged Code?
            //Q : What are the generations of Garbage collector (Gen-0/1/2)?
            //Q : How the garbage Collector Works?



            //Q : What is IDisposable interface or Using statement?
            Employee empobj = new Employee();




            #endregion




            #region What is "Ref" Keyword And How To Use it?

            int newValue = 50;
            RefExample(ref newValue, out int outputValues);

            #endregion


            Console.ReadLine();
        }







        #region Static Methods

        #region Boxing Vs UnBoxing

        public static void Boxing(object input)
        {
            Console.WriteLine($"Boxing {input} ");
        }

        public static void UnBoxing(object input)
        {
            var convertedValue = (int)input;
            Console.WriteLine($"Unboxing {convertedValue} ");
        }

        #endregion

        public static void RefExample(in int input, out int outPut)
        {
            Console.WriteLine($"Input value is {input}");
           // input = 60;
            outPut = input * 2;
            Console.WriteLine($"Value is changed  {input}");
        }

        #endregion

    }
}