namespace ExercicioFixMatriz
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("LINHAS | COLUNAS");
            int[] inputTb = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
            int linhas = inputTb[0];
            int colunas = inputTb[1];

            int[,] mat = new int[linhas, colunas];
            for (int i = 0; i < linhas; i++) 
            {
                Console.Write($"L#{i}: ");
                int[] numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();
                for (int j = 0; j < linhas; j++) 
                {
                    mat[i, j] = numbers[j];
                }
            }
            int search = int.Parse(Console.ReadLine());

            //x linhas
            //y colunas 
            for (int x = 0; x < linhas; x++)
            {
                for (int y = 0; y < colunas; y++)
                {
                    if (mat[x, y] == search)
                    {
                        Console.WriteLine($"Position {x}, {y}:");
                        if (y > 0)
                        {
                            Console.WriteLine($"Left: {mat[x, y-1]}");
                        }
                        if(x > 0)
                        {
                            Console.WriteLine($"Up: {mat[x-1, y]}");
                        }
                        if(y < colunas - 1)
                        {
                            Console.WriteLine($"Right: {mat[x, y+1]}");
                        }
                        if(x < linhas - 1)
                        {
                            Console.WriteLine($"Down: {mat[x+1,y]}");
                        }
                    }   
                }
            }
        }
    }
}
