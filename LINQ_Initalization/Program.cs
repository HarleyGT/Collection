using System.Linq;
namespace LINQ_Initalization
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Specify the data source
            int[] numbers = new int[] { 2, 3, 4, 5 };

            // Define the query expression
            IEnumerable<int> result = numbers
                .Where(x => x % 2 == 0)
                .Select(x => x * 10);

            // Execute the query
            foreach (var item in numbers)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
            foreach (var x in result)
            {
                Console.Write(x + " ");
            }
        }
    }
}
