// See https://aka.ms/new-console-template for more information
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
        int oi;
        oi = 0;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.WriteLine("Escolha qual projeto do Estrutura Condicional deseja abrir: (Ex: 01)");
            Console.WriteLine("Exercício 01: ??? \nExercício 02: ??? \nExercício 03: ??? \nExercício 04: ??? \nExercício 05: ??? \nEncerrar: 00 \n");
            Console.Write("(00|01|02|03|04|05) Escolha: ");

            int function = int.Parse(Console.ReadLine());

            switch (function)
            {
                case 0:
                    Console.WriteLine("Encerrando...");
                    break;
                case 1:
                    Exer01();
                    break;
                case 2:
                    Exer02();
                    break;
                case 3:
                    Exer03();
                    break;
                case 4:
                    Exer04();
                    break;
                case 5:
                    Exer05();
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

            Console.Write("Digite um némero inteiro: ");
            int num  = int.Parse(Console.ReadLine());

            if (num >= 0)
            {
                Console.WriteLine("NÃO É NEGATIVO");
            }
            else
            {
                Console.WriteLine("NEGATIVO");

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

            Console.Write("Digite um número inteiro: ");
            int num = int.Parse(Console.ReadLine());

            int rest = num % 2;
            if (rest == 0) {
                Console.WriteLine("PAR");
            }
            else
            {
                Console.WriteLine("IMPAR");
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

    public static void Exer03()
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.Clear();

            //==========(Código Resposta Abaixo)==========

            Console.Write("Digite dois valores inteiros: ");
            string[] input = Console.ReadLine().Split();
            int num1 = int.Parse(input[0]);
            int num2 = int.Parse(input[1]);


            if (num1 % num2 == 0 || num2 % num1 == 0)
            {
                Console.WriteLine("São Multiplos");
            }
            else
            {
                Console.WriteLine("Não são Multiplos");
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

    public static void Exer04()
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.Clear();

            //==========(Código Resposta Abaixo)==========

            int duracao;

            Console.Write("Digite o hora de início e fim do jogo: ");
            string[] input = Console.ReadLine().Split();
            int hInicio = int.Parse(input[0]);
            int hFim = int.Parse(input[1]);

            if (hInicio < hFim)
            {
                duracao = hFim - hInicio;
            }
            else
            {
                duracao = 24 - hInicio + hFim;
            }

            Console.WriteLine($"O JOGO DUROU {duracao} HORA(S)");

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

    public static void Exer05()
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.Clear();

            //==========(Código Resposta Abaixo)==========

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