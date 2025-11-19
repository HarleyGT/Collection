// See https://aka.ms/new-console-template for more information
using Cap04_au40;
using System;
using System.Globalization;
using System.Text.Json.Serialization.Metadata;
using static System.Runtime.InteropServices.JavaScript.JSType;


class Program
{
    static void Main()
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.WriteLine("Escolha qual projeto do Introdução à Programação Orientada a Objetos deseja abrir: (Ex: 01)");
            Console.WriteLine("Exercício 01: Apresenta pessoa mais velha \nExercício 02: Calcula média salárial \nEncerrar: 00 \n");
            Console.Write("(00|01|02) Escolha: ");

            int function = int.Parse(Console.ReadLine());

            switch (function)
            {
                case 0:
                    Console.WriteLine("Encerrando...");
                    exit = false;
                    break;
                case 1:
                    Exer01();
                    break;
                case 2:
                    Exer02();
                    break;
                default:
                    Console.WriteLine("\nOpção inválida\n");
                    break;
            }
        }
    }

    public static void Exer01()
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.Clear();

            //==========(Código Resposta Abaixo)==========

            Pessoa pessoa1, pessoa2;
            pessoa1 = new Pessoa();
            pessoa2 = new Pessoa();

            Console.WriteLine("Dados da primeira pessoa:");
            Console.Write("Nome: ");
            pessoa1.name = Console.ReadLine();
            Console.Write("Idade: ");
            pessoa1.age = int.Parse(Console.ReadLine());

            Console.WriteLine("Dados da segunda pessoa:");
            Console.Write("Nome: ");
            pessoa2.name = Console.ReadLine();
            Console.Write("Idade: ");
            pessoa2.age = int.Parse(Console.ReadLine());

            if (pessoa1.age > pessoa2.age)
            {
                Console.WriteLine($"Pessoa mais velha: {pessoa1.name}");

            }
            else if (pessoa1.age < pessoa2.age)
            {
                Console.WriteLine($"Pessoa mais velha {pessoa2.name}");

            }
            else
            {
                Console.WriteLine("Ambas as pessoas tem a mesma idade!");
            }

            //===============(Fim Resposta)===============

            Console.WriteLine();
            Console.Write("Repetir Processo? (Y/N) ");
            string i = Console.ReadLine();
            if (i == "N" || i == "n")
            {
                Console.Clear();
                exit = false;
            }

        }
    }

    public static void Exer02()
    {

        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.Clear();

            //==========(Código Resposta Abaixo)==========

            Funcionario func1, func2;
            func1 = new Funcionario();
            func2 = new Funcionario();

            Console.WriteLine("Dados do primeiro funcionário:");
            Console.Write("Nome: ");
            func1.name = Console.ReadLine();
            Console.Write("Salário: ");
            func1.salary = double.Parse(Console.ReadLine(),CultureInfo.InvariantCulture);

            Console.WriteLine("Dados do primeiro funcionário:");
            Console.Write("Nome: ");
            func2.name = Console.ReadLine();
            Console.Write("Salário: ");
            func2.salary = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double med = (func1.salary + func2.salary) / 2;

            Console.WriteLine("Salário médio = " + med.ToString("F2", CultureInfo.InvariantCulture));

            //===============(Fim Resposta)===============

            Console.WriteLine();
            Console.Write("Repetir Processo? (Y/N) ");
            string i = Console.ReadLine();
            if (i == "N" || i == "n")
            {
                Console.Clear();
                exit = false;
            }

        }
    }
}