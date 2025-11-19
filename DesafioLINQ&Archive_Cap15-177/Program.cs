using DesafioLINQ_Archive_Cap15_177.Entities;
using System.Globalization;
namespace DesafioLINQ_Archive_Cap15_177
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //C:\Users\harley.goncalves_gru\Desktop\Anotações\Udemy\C#\Projetos Programação\Codigos de Manipulação de Arquivos\Cap15_Archive\DesafioLINQ&Archive.csv
            List<Employee> employees = new List<Employee>();
            Console.Write("Enter full file path: ");
            string filePath = Console.ReadLine();

            Console.Write("Enter salary: ");
            double salaryCut = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            try
            {
                using (StreamReader sr = new StreamReader(filePath))
                {
                    while (!sr.EndOfStream)
                    {
                        string[] line = sr.ReadLine().Split(',');
                        string name = line[0];
                        string email = line[1];
                        double salary = double.Parse(line[2], CultureInfo.InvariantCulture);
                        employees.Add(new Employee(name, email, salary));
                    }
                }

                var richEmail = employees.Where(emp => emp.Salary > salaryCut).DefaultIfEmpty().Select(emp => emp.Email);
                var mSalary = employees.Where(emp => emp.Name[0] == 'M').Sum(emp => emp.Salary);
                foreach (string mail in richEmail)
                {
                    Console.WriteLine(mail);
                }
                Console.WriteLine("Sum of the salary of people whose name starts with 'M': " + mSalary.ToString("F2", CultureInfo.InvariantCulture));
            }
            catch (IOException e)
            {
                Console.WriteLine("Error: " + e);
            }

        }
    }
}
