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
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.WriteLine("Escolha qual projeto do Estrutura Sequencial deseja abrir: (Ex: 01)");
            Console.WriteLine("Exercício 01: Calcula Soma \nExercício 02: Calcula Raio \nExercício 03: Calcula Diferença \nExercício 04: Calcula Salários \nExercício 05: Calcula Valor Compra \nExercício 06: Calcula Área \nEncerrar: 00 \n");
            Console.Write("(00|01|02|03|04|05|06) Escolha: ");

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
                case 3:
                    Exer03();
                    break;
                case 4:
                    Exer04();
                    break;
                case 5:
                    Exer05();
                    break;
                case 6:
                    Exer06();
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

            //===========================================

            Console.Write("Digite o primeiro valor: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Digite o segundo valor: ");
            int num2 = int.Parse(Console.ReadLine());

            int result = num1 + num2;

            Console.WriteLine($"SOMA = {result}");

            //===========================================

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

            //===========================================

            Console.Write("Digite o raio do círculo: ");
            double r = double.Parse(Console.ReadLine());

            double pi = 3.14159;
            double result = Math.Round(r * r * pi, 4);

            Console.WriteLine($"A={result}");

            //===========================================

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

            //===========================================

            Console.Write("Primeito Valor: ");
            int A = int.Parse(Console.ReadLine());
            Console.Write("Segundo Valor: ");
            int B = int.Parse(Console.ReadLine());
            Console.Write("Tercerio Valor: ");
            int C = int.Parse(Console.ReadLine());
            Console.Write("Quarto Valor: ");
            int D = int.Parse(Console.ReadLine());

            int resultado = A * B - C * D;

            Console.WriteLine("DIFERENÇA = " + resultado);

            //============================================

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

            //===========================================

            Console.Write("Número do funcionário: ");
            int workNum = int.Parse(Console.ReadLine());
            Console.Write("Número de horas trabalhadas: ");
            int workHours = int.Parse(Console.ReadLine());
            Console.Write("Salário por hora: ");
            double salaryHour = double.Parse(Console.ReadLine());


            double salary = Math.Round(salaryHour * workHours, 2);


            Console.WriteLine("Number = " + workNum);
            Console.WriteLine("Salary = U$ " + salary.ToString("F2"));

            //===========================================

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

            //===========================================

            int id1, id2, quant1, quant2;
            double valUnid1, valUnid2;

            Console.WriteLine("Digite o código, numero de peças e valor unitário da primeira peça (Ex: 12 1 5.25)");
            string[] input = Console.ReadLine().Split(" ");
            id1 = int.Parse(input[0]);
            quant1 = int.Parse(input[1]);
            valUnid1 = double.Parse(input[2]);

            Console.WriteLine("Digite o código, numero de peças e valor unitário da segunda peça (Ex: 12 1 5.10)");
            string[] input2 = Console.ReadLine().Split(" ");
            id2 = int.Parse(input2[0]);
            quant2 = int.Parse(input2[1]);
            valUnid2 = double.Parse(input2[2]);

            double valTotal = Math.Round(quant1 * valUnid1 + quant2 * valUnid2, 2);

            Console.WriteLine("Valor a pagar: R$ " + valTotal.ToString("F2", CultureInfo.InvariantCulture));

            //===========================================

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
    public static void Exer06()
    {
        // Define a cultura global como InvariantCulture (usa "." como separador decimal)
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.InvariantCulture;

        bool exit = true;
        while (exit == true)
        {
            Console.Clear();

            //===========================================
            Console.WriteLine("Digite 3 valores (Ex: 3.0 4.0 5.2)");
            float A, B, C;
            Console.WriteLine();
            string[] input = Console.ReadLine().Split(" ");
            A = float.Parse(input[0]);
            B = float.Parse(input[1]);
            C = float.Parse(input[2]);

            Console.WriteLine();

            //triagunlo retangulo base A * A, Altura C * C = raiz quadrada da ipotenusa

            //a) Triangulo retângulo A * C / 2
            float areaTriRet = A * C / 2;

            //b) Círculo = r * r * pi;
            float areaCirc = (float)(C * C * 3.14159);

            //c) Trapézio A = ((A1 + B2) * C) / 2,
            float areaTrap = ((A + B) * C) / 2;

            //d) Quadrado A = B * B
            float areaQuad = B * B;

            //e) Retângulo A = A * B
            float areaRet = A * B;

            Console.WriteLine("TRIANGULO: " + areaTriRet.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine("CIRCULO: " + areaCirc.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine("TRAPEZIO: " + areaTrap.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine("QUADRADO: " + areaQuad.ToString("F3", CultureInfo.InvariantCulture));
            Console.WriteLine("RETANGULO: " + areaRet.ToString("F3", CultureInfo.InvariantCulture));

            //===========================================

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