using System.Drawing;

namespace TiposReferenciaValor
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string nome = "Girafa";
            double valor = 900.00;
            int quantidade = 0;
            Class p1;
            Class p2;
            p1 = new Class(nome, valor, quantidade);
            nome = "Rato";
            valor = 30.00;
            quantidade = 1;
            p2 = new Class(nome, valor, quantidade);
            Console.WriteLine(p2);


            Point p;
            p.X = 10;
            p.Y = 20;
            p2 = p1;

            Console.WriteLine(p);
            Console.WriteLine(p1);
            Console.WriteLine(p2);
        }
    }
}