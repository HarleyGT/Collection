using Action_ForEach.Entities;
using System.Collections.Generic;
namespace Action_ForEach
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> list = new List<Product>();

            list.Add(new Product("TV", 900.00));
            list.Add(new Product("Mouse", 50.00));
            list.Add(new Product("Tablet", 350.50));
            list.Add(new Product("HD Case", 80.90));

            /*
            list.ForEach(p => { p.Price += p.Price * 0.1; });
            foreach (Product p in list)
            {
                Console.WriteLine(p);
            }
            */
            UpdatePrice(list);
        }

        static void UpdatePrice(List<Product> list)
        {
            Action<Product> act = p => { p.Price += p.Price * 0.1; };
            list.ForEach(act);

            foreach (Product item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
}
