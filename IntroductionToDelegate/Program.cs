using IntroductionToDelegate.Services;
namespace IntroductionToDelegate
{
    delegate void BinaryNumericOperation(double n1, double n2);
    delegate void BinaryOperation(double n1);
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 10;
            double b = 12;

            BinaryNumericOperation op = CalculationService.Max;
            op += CalculationService.Sum;
            BinaryOperation op1 = CalculationService.Square;

            op(a, b);
            op1(b);
        }
    }
}
