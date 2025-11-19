using bancoExFix;
using System.Globalization;

internal class Program
{
    private static void Main(string[] args)
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;


        ContaBancaria account;
        double val = 0;
        Console.Write("Entre o número da conta: ");
        int accNum = int.Parse(Console.ReadLine());

        Console.Write("Entre o titular da conta: ");
        string holder = Console.ReadLine();

        Console.Write("Haverá depósito inicial (s/n)? ");
        string initial = Console.ReadLine();
        if (initial == "s" || initial == "S")
        {
            Console.Write("Entre com o valor de depósito inicial: ");
            val = double.Parse(Console.ReadLine());
            account = new ContaBancaria(accNum, holder, val);
        }
        else 
        {
            account = new ContaBancaria(accNum, holder);
        }

        Console.WriteLine();
        Console.WriteLine($"Dados da conta: \n{account}");

        Console.WriteLine();
        Console.Write("Entre um valor para depósito: ");
        val = double.Parse(Console.ReadLine());
        account.Deposito(val);
        Console.WriteLine($"Dados da conta atualizados: \n{account}");

        Console.WriteLine();
        Console.Write("Entre um valor para saque: ");
        val = double.Parse(Console.ReadLine());
        account.Saque(val);
        Console.WriteLine($"Dados da conta atualizados: \n{account}");
    }
}