using ModificadorParams;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Digite os números que deseja somar separados por espaços");
        string input = Console.ReadLine();
        double[] numeros = input
            .Split(' ')
            .Select(double.Parse)
            .ToArray();

        double result = Calculator.Sum(numeros);

        Console.WriteLine($"Resultado da soma: {result}");
    }
}