using DesafioInterface.Entities;
using DesafioInterface.Services;
using System.Drawing;
using System.Globalization;
//using System.Diagnostics.Contracts;

namespace DesafioInterface
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter contract data");
            Console.Write("Number: ");
            int number = int.Parse(Console.ReadLine());

            Console.Write("Date (dd/MM/yyyy): ");
            DateTime month = DateTime.Parse(Console.ReadLine());

            Console.Write("Contract Value: ");
            double value = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.Write("Enter number of installments: ");
            int numInstallments = int.Parse(Console.ReadLine());

            Contract myContract = new Contract(number, month, value);
            ContractService contractService = new ContractService(new PaypalMethodService());
            contractService.ProcessInstallment(myContract, numInstallments);

            Console.WriteLine("Installments:");
            foreach (Installments installment in myContract.Installments)
            {
                Console.WriteLine(installment);
            }
        }
    }
}
