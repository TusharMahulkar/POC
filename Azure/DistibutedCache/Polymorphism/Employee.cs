
namespace Learning.Polymorphism
{
    public abstract class ITEmployee
    {
        public abstract void Work();
    }

    public class Developer : ITEmployee
    {
        public override void Work()
        {
            Console.WriteLine("Coding is the Work.");
        }
    }

    public class Manager : ITEmployee
    {
        public override void Work()
        {
            Console.WriteLine("Manage the Projects.");
        }
    }

    public class HR : ITEmployee
    {
        public override void Work()
        {
            Console.WriteLine("Manage the People");
        }
    }

}
