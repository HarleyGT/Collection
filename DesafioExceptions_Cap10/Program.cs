using DesafioExceptions_Cap10.Entities;
using DesafioExceptions_Cap10.Entities.Exceptions;
using System.Globalization;
using System.Security.Principal;
namespace DesafioExceptions_Cap10
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Enter account data");
            Console.Write("Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Holder: ");
            string name = Console.ReadLine();

            Console.Write("Initial balance: ");
            double balance = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Withdraw limit: ");
            double drawLimit = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Account account = new Account(number, name, balance, drawLimit);

            Console.WriteLine();
            Console.Write("Enter amount for withdraw: ");
            double drawAmount = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);


            try
            {
                account.Withdraw(drawAmount);
                Console.Write($"New balance: {account.Balance.ToString("F2", CultureInfo.InvariantCulture)}\n\n\n");
                Console.WriteLine();
            }
            catch (DomainException e)
            {
                Console.WriteLine($"Witdraw error: {e.Message}\n\n\n");
                Console.WriteLine();
            }
            catch (FormatException e)
            {
                Console.WriteLine($"Format ERROR {e.Message}\n\n\n");
                Console.WriteLine();
            }
            catch (Exception e)
            {
                Console.WriteLine($"Unexpected ERROR! {e.Message}\n\n\n");
                Console.WriteLine();
            }
        }
    }
}
