namespace ExtensionMethods
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DateTime dt = new DateTime(2018, 11, 16, 8, 10, 45);
            Console.WriteLine($"Elapsed time between {dt.ToString("dd/MM/yyyy HH:mm-ss")} and {DateTime.Now.ToString("dd/MM/yyyy HH:mm-ss")} is: " + dt.ElapsedTime());

            string s1 = "Good morning dear students!";
            Console.WriteLine(s1 + ": " + s1.Cut(8));
        }
    }
}
