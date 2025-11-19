using ExFixVet;
using System;

internal class Program
{
    private static void Main(string[] args)
    {
        //if (vect[i] != null
        int N;
        bool repeat = false;
        Rent[] aluguel = new Rent[10];
        do
        {
            Console.Write("How many rooms will be rented? ");
            N = int.Parse(Console.ReadLine());
            if (N > 10)
            {
                Console.WriteLine("There's only 10 rooms");
                Console.WriteLine("");
                repeat = true;
            }
            else if (N <= 0)
            {
                Console.WriteLine("You can't rent zero or negative rooms");
                Console.WriteLine("");
                repeat = true;
            }
            else
                repeat = false;

        } while (repeat);


        for (int i = 1; i <= N; i++)
        {
            Console.WriteLine();
            Console.WriteLine($"Rent #{i}");
            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("E-mail: ");
            string email = Console.ReadLine();

            do
            {
                Console.Write("Room: ");
                int quarto = int.Parse(Console.ReadLine());

                if (quarto <= 0 || quarto > 10)
                {
                    Console.WriteLine("This room doesn't exist!");
                    Console.WriteLine("");
                    repeat = true;
                }
                else
                {
                    if (aluguel[quarto - 1] == null)
                    {
                        aluguel[quarto - 1] = new Rent(name, email, quarto);
                        repeat = false;
                    }
                    else
                    {
                        //Console.WriteLine($"Room #{0} is occupied!", quarto);
                        Console.WriteLine($"Room #{quarto} is occupied!");
                        Console.WriteLine("");
                        repeat = true;
                    }
                }
            } while (repeat);
            Console.WriteLine();
        }

        Console.WriteLine("Busy rooms: ");
        for (int i = 0; i < 10; i++)
        {
            if (aluguel[i] != null)
                Console.WriteLine($"{aluguel[i].Room}: {aluguel[i].Name}, {aluguel[i].Email}");
        }
        Console.ReadKey();
    }
}