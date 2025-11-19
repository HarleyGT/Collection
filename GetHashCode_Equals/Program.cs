using GetHashCode_Equals.Entities;
namespace GetHashCode_Equals
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Client a = new Client { Name = "Maria", Email = "maria@gmail.com"};
            Client b = new Client { Name = "Charlotte", Email = "char@gmail.com"};

            Console.WriteLine(a.Equals(b));
            Console.WriteLine(a == b);
            Console.WriteLine(a.GetHashCode());
            Console.WriteLine(b.GetHashCode());

            if(a.GetHashCode() == b.GetHashCode())
            {
                Console.WriteLine("Engualsinho");
            }
            else { Console.WriteLine("Diferentinho"); }

        }
    }
}
