namespace Matrizes
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[,,] mat = new double[,,]
            { { 
                    { 1, 2, 3 }, 
                    { 4, 5, 6 },
                    { 7, 8, 9 }
            },
            {       { 10, 11, 12 },
                    { 13, 14, 15 },
                    { 16, 17, 18 }
            } };

            double[,] math = new double[,]
            {
                { 7, 8, 9 },
                { 4, 5, 6 }
            };

            //Quantidade de itens
            Console.WriteLine(mat.Length);

            //Quantidade de linhas 
            Console.WriteLine(mat.Rank);

            Console.WriteLine(mat.GetLength(0)); //quantidade de linhas
            Console.WriteLine(mat.GetLength(1)); //quantidade de colunas
        }
    }
}
