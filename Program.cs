namespace Multilevel_inheritance
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employ e = new Employ();
            e.Display();
            Manager m= new Manager();
            m.Display();
            PartTimeEmploy p= new PartTimeEmploy();
            p.Display();
        }
    }
}
