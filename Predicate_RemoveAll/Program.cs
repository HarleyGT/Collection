using Predicate_RemoveAll.Entities;

namespace Predicate_RemoveAll
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Product> list = new List<Product>();

            list.Add(new Product("TV", 9000.00));
            list.Add(new Product("Mouse", 50.0));
            list.Add(new Product("Tablet", 350.50));
            list.Add(new Product("HD case", 80.90));

            list.RemoveAll(ProductTest);
            foreach (Product p in list)
            {
                Console.WriteLine(p);
            }
        }

        public static bool ProductTest(Product p)
        {
            return p.Price >= 100.00;
        }
    }
}
