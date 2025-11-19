using Enumeracoes.Entities;
using Enumeracoes.Entities.Enums;

namespace Enumeracoes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order
            {
                Id = 1080,
                Moment = DateTime.Now,
                Status = OrderStatus.PendingPayment
            };

            Console.WriteLine(order);

            string texto = OrderStatus.Delivered.ToString();

            //OrderStatus os Enum.Parse<OrderStatus>("");
            OrderStatus hs = (OrderStatus)Enum.Parse(typeof(OrderStatus), "Delivered");

            OrderStatus os; Enum.TryParse("Shipped", out os);

            Console.WriteLine(texto);
        }
    }
}
