// See https://aka.ms/new-console-template for more information
using System;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;

class Program
{
    static void Main()
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        Console.WriteLine("Entre com seu nome completo:");
        string nameCompl = Console.ReadLine();
        Console.WriteLine("Quantos quartos tem sua casa?");
        int roomsHouse = int.Parse(Console.ReadLine());
        Console.WriteLine("Entre com o preço de um produto:");
        double productVal = double.Parse(Console.ReadLine());
        Console.WriteLine("Entre seu último nome, idade e altura (mesma linha):");
        string[] input = Console.ReadLine().Split(' ');
        string lastName = input[0];
        int age = int.Parse(input[1]);
        double height = double.Parse(input[2]);
     
        Console.WriteLine
        ($"{nameCompl}\n{roomsHouse}\n{productVal}\n{lastName}\n{age}\n{height}");

    
    }
}