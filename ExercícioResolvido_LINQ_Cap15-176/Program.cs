using ExercícioResolvido_LINQ_Cap15_176.NewFolder;
using System.Globalization;
using System.Linq;

namespace ExercícioResolvido_LINQ_Cap15_176
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //C:\Users\harley.goncalves_gru\Desktop\Anotações\Udemy\C#\Projetos Programação\Codigos de Manipulação de Arquivos\Cap15_Archive\Input_LINQ-Resolv.csv
            Console.Write("Enter full file path: ");
            string filePath = Console.ReadLine();

            List<Products> products = new List<Products>();

            using (StreamReader sr = File.OpenText(filePath))
            {
                while (!sr.EndOfStream)
                {
                    string[] line = sr.ReadLine().Split(",");
                    string name = line[0];
                    double price = double.Parse(line[1], CultureInfo.InvariantCulture);
                    products.Add(new Products(name, price));
                }
            }
            
            var avg = products.Select(p => p.Price).DefaultIfEmpty(0.0).Average();
            Console.WriteLine("Average price = " + avg.ToString("F2", CultureInfo.InvariantCulture));

            var belowAvg = products.Where(p => p.Price < avg).OrderByDescending(p => p.Name).Select(p => p.Name);
            foreach (string item in belowAvg)
            {
                Console.WriteLine(item);
            }
        }
    }
}
