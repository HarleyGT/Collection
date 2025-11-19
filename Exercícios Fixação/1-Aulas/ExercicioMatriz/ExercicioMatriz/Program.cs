namespace ExercicioMatriz
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int N = int.Parse(Console.ReadLine());

            int[,] mat = new int[N, N];
            for (int i = 0; i < N; i++)
            {
                Console.Write($"# {i}: ");
                int[] numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

                for (int j = 0; j < N; j++)
                {
                    mat[i, j] = numbers[j];
                }

                /*int i2 = 0;
                foreach (int number in numbers)
                {
                    if (i2 == 3)
                        i2 = 0;
                    mat[i, i2] = number;
                    i2 = i2+1;
                }*/
            }
            //dia 2
            Console.WriteLine();
            Console.WriteLine("Main diagonal:");

            string diagonal = "";
            for (int i = 0; i < N; i++)
            {
                diagonal = diagonal + mat[i, i] + " ";
            }
            Console.WriteLine(diagonal);

            int negativeCount = 0;
            foreach (int number in mat)
            {
                if (number <= 0)
                {
                    negativeCount++;
                }
            }
            Console.WriteLine("Negative numbers = " + negativeCount);

            //exibir todos que tem n coluna e n linha identicos 
            //aiai
            ///Don3 variaveis adicionando e separando por input adionando ás devidas casas da matriz

        }
    }
}
