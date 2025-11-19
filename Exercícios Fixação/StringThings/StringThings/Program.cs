using System.Globalization;

namespace StringThings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string original = "abcde FGHIJ ABC abc DEFG   \n";
            string s1 = original.ToUpper();
            string s2 = original.ToLower();
            string s3 = original.Trim();
            int n1 = original.IndexOf("bc");
            int n2 = original.LastIndexOf("bc");
            string s4 = original.Substring(3);
            string s5 = original.Substring(3, 5);
            string s6 = original.Replace('a', 'x');
            string s7 = original.Replace("abc", "xy");
            bool b1 = String.IsNullOrEmpty(original);
            bool b2 = String.IsNullOrWhiteSpace(original);

            Console.WriteLine("======String manipulation======");
            Console.WriteLine("Index                    -0123456789..."   );
            Console.WriteLine("Original:                -" + original + "|");
            Console.WriteLine();
            Console.WriteLine("ToUpper:                 -" + s1 + "|");
            Console.WriteLine("ToLower:                 -" + s2 + "|"); 
            Console.WriteLine("Trim:                    -" + s3 + "|");

            Console.WriteLine("IndexOf('bc'):           -" + n1 + "|");
            Console.WriteLine("LastIndexOf('bc'):       _" + n2 + "|");

            Console.WriteLine("Substring(3):            -" + s4 + "|");
            Console.WriteLine("Substring(3, 5):         -" + s5 + "|");
            Console.WriteLine("Replace('a', 'x'):       -" + s6 + "|");
            Console.WriteLine("Replace('abc', 'xy'):    -" + s7 + "|");

            Console.WriteLine("IsNullOrEmpty:           -" + b1 + "|");
            Console.WriteLine("IsNullOrWhiteSpace:      -" + b2 + "|");

            /*
            Representa um INSTANTE
            É um tipo de valor (srtuct)

            https://msdn.microsoft.com/en-us/library/system.datetime(v=vs.110).aspx

            Agenda
                Representação interna
                Instanciação: construtores, builders / conversão String -> DateTime
                Formatação: DateTime -> String

            Representação interna

            Um objeto DateTime internamente armazena:
                O número de "ticks" (100 nanosegundos) desde a meia noite do dia 1 de janeiro do ano 1 da era comum
            */

            Console.WriteLine("\n \n \n");
            Console.WriteLine("======DateTime======");
            Console.WriteLine();
            DateTime d1 = DateTime.Now;
            Console.WriteLine(d1);
            Console.WriteLine(d1.Ticks);


            d1 = DateTime.Now;
            Console.WriteLine(d1.Ticks);

            //Construtores:
            d1 = new DateTime(2025, 10, 20);
            DateTime d2 = new DateTime(2025, 10, 20, 15, 02, 57);
            DateTime d3 = new DateTime(2025, 10, 20, 15, 09, 05, 500);

            //Builders:
            DateTime d4 = DateTime.Now;
            DateTime d5 = DateTime.Today;
            DateTime d6 = DateTime.UtcNow;

            //Parse para datas
            DateTime d7 = DateTime.Parse("2000-08-15");
            DateTime d8 = DateTime.Parse("2000-08-15 13:05:08");

            DateTime d9 = DateTime.ParseExact("2000-08-15", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            DateTime d10 = DateTime.ParseExact("15/08/2000 13:05:58", "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

            Console.WriteLine();
            Console.WriteLine(d1);
            Console.WriteLine(d2);
            Console.WriteLine(d3);
            Console.WriteLine();
            Console.WriteLine("Data e hora atual:   " + d4);
            Console.WriteLine("Apenas Data atual:   " + d5);
            Console.WriteLine("Horário Global:      " + d6);
            Console.WriteLine();
            Console.WriteLine("2000-08-15 >                                         " + d7);
            Console.WriteLine("2000-08-15 13:05:08 >                                " + d8);
            Console.WriteLine("2000-08-15 com yyyy-MM-dd >                          " + d9);
            Console.WriteLine("15/08/2000 13:05:58 com dd/MM/yyyy HH:mm:ss >        " + d10);

            Console.WriteLine("\n \n \n");
            Console.WriteLine("======TimeSpan======");

            TimeSpan t1 = new TimeSpan();
            TimeSpan t2 = new TimeSpan(900000000L);
            TimeSpan t3 = new TimeSpan(2, 11, 21);

            //From
            TimeSpan t4 = TimeSpan.FromDays(25.6);
            TimeSpan t5 = TimeSpan.FromHours(32);
            TimeSpan t6 = TimeSpan.FromMinutes(365);
            TimeSpan t7 = TimeSpan.FromSeconds(7000000000L);
            TimeSpan t8 = TimeSpan.FromMilliseconds(5.2);
            TimeSpan t9 = TimeSpan.FromMicroseconds(5.1);
            TimeSpan t10 = TimeSpan.FromTicks(5);

            Console.WriteLine("Nada           = " + t1);
            Console.WriteLine("900Mticks      = " + t2);
            Console.WriteLine("2, 11, 21      = " + t3);
            Console.WriteLine("Dias           = " + t4);
            Console.WriteLine("Horas          = " + t5);
            Console.WriteLine("Minutos        = " + t6);
            Console.WriteLine("Segundos       = " + t7);
            Console.WriteLine("Milisegundos   = " + t8);
            Console.WriteLine("Microsegundos  = " + t9);
            Console.WriteLine("Ticks          = " + t10);
            TimeSpan timeSpan = TimeSpan.FromSeconds(10);
        }
    }
}
