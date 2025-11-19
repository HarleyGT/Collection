using System.Globalization;
using System.Net.Http.Headers;
using DesafioEnum_Comp_Cap08.Entities;
using DesafioEnum_Comp_Cap08.Entities.Enums;
namespace DesafioEnum_Comp_Cap08
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter client data: ");
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            Console.Write("Birth date (DD/MM/YYYY): ");
            DateTime birthDate = DateTime.Parse(Console.ReadLine());
            Console.WriteLine();

            Console.WriteLine("Enter order data: ");
            Console.Write("Status: ");
            OrderStatus status = (OrderStatus)Enum.Parse(typeof(OrderStatus), Console.ReadLine());

            Client client = new Client(name, email, birthDate);
            Order order = new Order(status, client);


            Console.Write("How many items to this order? ");


            int n = int.Parse(Console.ReadLine());

            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"Enter #{i} item data:");
                Console.Write("Product name: ");
                string productName = Console.ReadLine();

                Console.Write("Product price: ");
                double prodPrice = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                Console.Write("Quantity: ");

                int prodQuant = int.Parse(Console.ReadLine());

                Product prod = new Product(productName, prodPrice);
                OrderItem orderI = new OrderItem(prodQuant, prodPrice, prod);
                order.AddItem(orderI);
            }

            Console.WriteLine();
            Console.WriteLine("ORDER SUMMARY:");
            Console.WriteLine(order);
            Console.WriteLine("\n\n\n");
        }
    }
}
