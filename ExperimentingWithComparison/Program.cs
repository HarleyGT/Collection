using ExperimentingWithComparison.Entities;
namespace ExperimentingWithComparison
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> list = new List<Product>();

            list.Add(new Product("TV", 900.00));
            list.Add(new Product("Notebook", 1200.00));
            list.Add(new Product("Tablet", 450.00));

            //1.list.Sort();
            //2.list.Sort(ComparePrducts)
            /*3.Comparison<Product> comp = CompareProducts;
             * 
             *  list.Sort(comp);
             */
            /*4.Comparison<Product> comp = (p1, p2) => p1.Name.ToUpper().CompareTo(p2.Name.ToUpper());
             * 
             * list.Sort(comp);
             */
            //5.list.Sort((p1, p2) => p1.Name.ToUpper().CompareTo(p2.Name.ToUpper()));

            list.Sort((p1, p2) => p1.Price.CompareTo(p2.Price));
            foreach (Product prod in list)
            {
                Console.WriteLine(prod);
            }
        }

        //2.
        static int CompareProducts(Product p1, Product p2)
        {
            return p1.Name.ToUpper().CompareTo(p2.Name.ToUpper());
        }
    }
}
