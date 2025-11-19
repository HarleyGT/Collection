// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;



namespace ExFix_04_48
{
    class Program
    {
        static void Main()
        {
            // Define a cultura global como InvariantCulture (usa "." como separador decimal)
            CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
            CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

            double cotDol;
            double buyDol;

            Console.Write("Qual é a cotação do dólar? ");
            cotDol = double.Parse(Console.ReadLine());

            Console.Write("Quantos dólares você vai comprar? ");
            buyDol = double.Parse(Console.ReadLine());

            Console.WriteLine("Valor a ser pago em reais = " + ConversorDeMoeda.ConversaoDolReal(cotDol, buyDol).ToString("F2"));
        }
    }
}
