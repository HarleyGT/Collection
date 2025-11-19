using System.Globalization;
using System.Reflection;
using RentingCars.Entities;
using RentingCars.Services;
namespace RentingCars
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter rental data");
            Console.Write("Car model: ");
            string model = Console.ReadLine();

            Console.Write("Pickup date (dd/MM/yyyy hh:mm): ");
            DateTime start = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            Console.Write("Return date (dd/MM/yyyy hh:mm): ");
            DateTime end = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);

            CarRental car = new CarRental(start, end, new Vehicle(model));

            Console.Write("Enter price per hour: ");
            double priceHour = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Enter price per day: ");
            double priceDay = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            RentalService service = new RentalService(priceHour, priceDay, new BrazilTaxService());
            service.ProcessInvoice(car);

            Console.WriteLine();
            Console.WriteLine("INVOICE");
            Console.WriteLine(car.Invoice);
        }
    }
}
