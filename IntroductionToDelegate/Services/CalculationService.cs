namespace IntroductionToDelegate.Services
{
    internal class CalculationService
    {
        double result;
        public static void Max(double x, double y)
        {
            double result = (x > y) ? x : y;
            Console.WriteLine(result);
        }
        public static void Sum(double x, double y)
        {
            double result = x + y;
            Console.WriteLine(result);
        }
        public static void Square(double x)
        {
            double result = x * x;
            Console.WriteLine(result);
        }
    }
}
