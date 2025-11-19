namespace usingGenerics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("How many values? ");
            int n = int.Parse(Console.ReadLine());

            PrintService<int> serv = new PrintService<int>();
            for (int i = 0; i < n; i++)
            {
                int val = int.Parse(Console.ReadLine());
                serv.AddValue(val);
            }

            serv.Print();
            Console.WriteLine("First: " + serv.First());
        }
    }
}
