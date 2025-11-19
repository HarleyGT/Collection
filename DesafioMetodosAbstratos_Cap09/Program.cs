using DesafioMetodosAbstratos_Cap09.Entities;
using System.Globalization;
namespace DesafioMetodosAbstratos_Cap09
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Taxpayer> list = new List<Taxpayer>(); 

            Console.Write("Enter the number of tax payers: \a");
            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine($"Tax payer #{i} data:");
                Console.Write("Individual or company (i/c): ");
                char ch = char.Parse(Console.ReadLine());

                Console.Write("Name: ");
                string name = Console.ReadLine();

                Console.Write("Anual income: ");
                double income = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                if (ch == 'i')
                {
                    Console.Write("Health expenditures: ");
                    double health = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                    list.Add(new Individual(name, income, health));
                }
                else
                {
                    Console.Write("Number of employees: ");
                    int employees = int.Parse(Console.ReadLine());
                    list.Add(new Corporation(name, income, employees));
                }
            }

            Console.WriteLine();
            double totalTax = 0;
            Console.WriteLine("TAXES PAID: ");
            foreach (Taxpayer taxpayer in list)
            {
                Console.WriteLine($"{taxpayer.Name}: ${taxpayer.Tax().ToString("F2", CultureInfo.InvariantCulture)}" );
                totalTax += taxpayer.Tax();
            }

            Console.WriteLine();
            Console.WriteLine($"TOTAL TAXES: ${totalTax.ToString("F2", CultureInfo.InvariantCulture)}");
        }
    }
}
