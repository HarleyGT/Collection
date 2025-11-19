using System.Collections.Generic;
using System.Globalization;
namespace Listas2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Employee> funcionario = new List<Employee>();
            Console.Write("How many employees will be registered? ");
            int n = int.Parse(Console.ReadLine());


            for (int i = 1; i <= n; i++)
            {
                Console.WriteLine("Employee #"+i);

                Console.Write("Id: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Name: ");
                string nome = Console.ReadLine();

                Console.Write("Salary: ");
                double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                funcionario.Add(new Employee(id, nome, salario));
                Console.WriteLine("");
            }

            Console.Write("Enter the employee id that will have salary increase: ");
            int funcid = int.Parse(Console.ReadLine());

            Employee emp = funcionario.Find(x => x.Id == funcid);

            if (emp != null)
            {
                Console.Write("Enter the percentage: ");
                double porcentagem = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                emp.increaseSalary(porcentagem);
            }
            else
                Console.WriteLine("This ID does not exist!");

            Console.WriteLine();
            Console.WriteLine("Updated list of employees:");
            foreach (Employee item in funcionario)
            {
                Console.WriteLine(item);
            }
        }
    }
}
