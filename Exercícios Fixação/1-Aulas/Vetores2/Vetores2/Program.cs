using Vetores2;
using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        int n = int.Parse(Console.ReadLine());



        Product[] vect = new Product[n];

        for (int i = 0; i < n; i++) 
        {
            string name = Console.ReadLine();
            double price = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            vect[i] = new Product(name, price);

        }

        double sum = 0.0;
        for (int i = 0; i < n; i++) 
        { 
            sum += vect[i].Price;
        }

        double avg = sum / n;
        Console.WriteLine($"AVERAGE PRICE = {avg.ToString("F2", CultureInfo.InvariantCulture)}");
    }
}