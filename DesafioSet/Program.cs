using System.Numerics;

namespace DesafioSet
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*string[] courses = { "A", "B", "C" };
            SortedSet<int> allStudents = new();

            foreach (var course in courses)
            {
                SortedSet<int> classroom = new();
                ReadStudents(classroom, course);
                allStudents.UnionWith(classroom);
            }

            Console.WriteLine($"Total students: {allStudents.Count}");*/

            int length = 999999;//144
            for (int i = 0; i <= length; i++)
            {
                Console.WriteLine($"{i} - {FibonacciBig(i)}");
            }

            /*
            SortedSet<int> classA = new SortedSet<int>();
            SortedSet<int> classB = new SortedSet<int>();
            SortedSet<int> classC = new SortedSet<int>();

            ReadStudents(classA, "A");
            ReadStudents(classB, "B");
            ReadStudents(classC, "C");

            SortedSet<int> classes = [.. classA];
            classes.UnionWith(classB);
            classes.UnionWith(classC);

            Console.WriteLine("Total students: " + classes.Count);
            */

        }

        static void ReadStudents (SortedSet<int> classroom, string courseName)
        {
            Console.Write($"How many students for course {courseName}? ");
            int studentsN = int.Parse(Console.ReadLine()!) ;
            for (int i = 0; i < studentsN; i++)
            {
                classroom.Add(int.Parse(Console.ReadLine()!));
            }
        }

        static BigInteger FibonacciBig(int n)
        {
            if (n <= 1) return n;
            BigInteger a = 0, b = 1, temp;
            for (int i = 2; i <= n; i++)
            {
                temp = a + b;
                a = b;
                b = temp;
            }
            return b;
        }
    }
}
