// See https://aka.ms/new-console-template for more information
using ExerciciosSecao04;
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
            Console.WriteLine("Exercício 01: Apresenta pessoa mais velha \nExercício 02: Calcula média salárial \nExercício 02: Calcula média salárial \nEncerrar: 00 \n");
            Console.Write("(00|01|02|03) Escolha: ");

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
            
            Retangulo ret = new Retangulo();

            Console.WriteLine("Entre com a largura e altura do retângulo:");
            Console.Write("Largura: ");
            ret.Largura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Altura: ");
            ret.Altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            

            Console.WriteLine("AREA = " + ret.Area().ToString("F2"), CultureInfo.InvariantCulture);
            Console.WriteLine("PERÍMETRO = " + ret.Perimetro().ToString("F2"), CultureInfo.InvariantCulture);
            Console.WriteLine("DIAGONAL = " + ret.Diagonal().ToString("F2"), CultureInfo.InvariantCulture);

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

            Funcionario f = new Funcionario();

            Console.Write("Nome: ");
            f.Nome = Console.ReadLine();
            Console.Write("Salário bruto: ");
            f.SalarioBruto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            Console.Write("Imposto: ");
            f.Imposto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            Console.WriteLine("\nFuncionário: " + f.Nome + ", " + f.SalarioLiquido().ToString("F2", CultureInfo.InvariantCulture) + "\n");

            Console.Write("Digite a porcentagem para aumentar o salário: ");
            double porcentagem = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            f.AumentarSalario(porcentagem);

            Console.WriteLine("\nDados atualizados: " + f.Nome + ", " + f.SalarioLiquido().ToString("F2", CultureInfo.InvariantCulture) + "\n");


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

            Aluno al = new Aluno();
            Console.Write("Nome do aluno: ");
            al.Nome = Console.ReadLine();
            Console.WriteLine("Digite as três notas do aluno:");
            al.Nota1 = double.Parse(Console.ReadLine());
            al.Nota2 = double.Parse(Console.ReadLine());
            al.Nota3 = double.Parse(Console.ReadLine());

            Console.WriteLine("NOTA FINAL = " + al.SomaNotas().ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine(al.Avaliacao());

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

