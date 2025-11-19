using System;
using System.Globalization;

namespace TimeThings
{
    internal class Program
    {
        static void Main(string[] args)
        {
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

            //Parse para datas:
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

            /*Propriedades
                
                Data (DateTime)
                Dia (int)
                Dia da Semana (DayOfWeek)
                Dia do Ano (int)
                Hora (int)
                Kind (DateTimeKind)
                Milisecond (int)
                Minute (int)
                Month (int)
                Second (int)
                Ticks (long)
                TimeOfDay (TimeSpan)
                Year (int)
            */
            //Demo

            DateTime d = new DateTime(2001, 8, 15, 13, 45, 58, 275);

            Console.WriteLine("\n \n");
            Console.WriteLine("Prop & Op com DateTime");
            Console.WriteLine();
            Console.WriteLine(d);
            Console.WriteLine("1)  Date: "          + d.Date);
            Console.WriteLine("2)  Day:  "          + d.Day);
            Console.WriteLine("3)  DayOfWeek: "     + d.DayOfWeek);
            Console.WriteLine("4)  DayOfYear: "     + d.DayOfYear);
            Console.WriteLine("5)  Hour:  "         + d.Hour);
            Console.WriteLine("6)  Kind: "          + d.Kind);
            Console.WriteLine("7)  Millisecond: "   + d.Millisecond);
            Console.WriteLine("8)  Minute: "        + d.Minute);
            Console.WriteLine("9)  Month: "         + d.Month);
            Console.WriteLine("10) Second:  "       + d.Second);
            Console.WriteLine("11) Ticks: "         + d.Ticks);
            Console.WriteLine("12) TimeOfDay: "     + d.TimeOfDay);
            Console.WriteLine("13) Year: "          + d.Year);


            //Formataçãoes em String
            Console.WriteLine();
            Console.WriteLine("Formatação (DateTime -> string)");
            d = new DateTime(2001, 8, 15, 13, 45, 58);

            string s1 = d.ToLongDateString();
            string s2 = d.ToLongTimeString();
            string s3 = d.ToShortDateString();
            string s4 = d.ToShortTimeString();
            string s5 = d.ToString();
            string s6 = d.ToString("dd-MM-yyyy HH:mm:ss");
            string s7 = d.ToString("yyyy/MM/dd HH:mm:ss.fff");

            Console.WriteLine(s1);
            Console.WriteLine(s2);
            Console.WriteLine(s3);
            Console.WriteLine(s4);
            Console.WriteLine(s5);
            Console.WriteLine(s6);
            Console.WriteLine(s7);


            //Formataçãoes em String
            Console.WriteLine();
            Console.WriteLine("Operações com Datetime");

            DateTime x = DateTime.Now;

            TimeSpan t23 = new TimeSpan();
            DateTime y = x.Add(t23);

            Console.WriteLine("\n \n \n");
            Console.WriteLine("======TimeSpan======");
            Console.WriteLine();
            TimeSpan t1 = new TimeSpan();
            TimeSpan t2 = new TimeSpan(900000000L);
            TimeSpan t3 = new TimeSpan(2, 11, 21);


            //Converte determinada quantia de tempo no seguinte modelo 0.00:00:00 (Dias.Horas:Minutos:Segundos).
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

            //Demo: MaxValue, MinValue, Zero
            Console.WriteLine();
            TimeSpan t11 = TimeSpan.MaxValue;
            TimeSpan t12 = TimeSpan.MinValue;
            TimeSpan t13 = TimeSpan.Zero;

            Console.WriteLine("Max Val TimeSpan: " + t11);
            Console.WriteLine("Min Val TimeSpan: " + t12);
            Console.WriteLine("Zerado: " + t13);

            //Demo Propriedades

            Console.WriteLine();
            TimeSpan t = new TimeSpan(2, 3, 5, 7, 11);
            Console.WriteLine(t);
            Console.WriteLine("Days:                " + t.Days);
            Console.WriteLine("Hours:               " + t.Hours);
            Console.WriteLine("Minutes:             " + t.Minutes);
            Console.WriteLine("Seconds:             " + t.Seconds);
            Console.WriteLine("Milliseconds:        " + t.Milliseconds);
            Console.WriteLine("Ticks:               " + t.Ticks);
            Console.WriteLine("TotalDays:           " + t.TotalDays);
            Console.WriteLine("TotalHours:          " + t.TotalHours);
            Console.WriteLine("TotalMinutes:        " + t.TotalMinutes);
            Console.WriteLine("TotalSeconds:        " + t.TotalSeconds);
            Console.WriteLine("TotalMilliseconds:   " + t.TotalMilliseconds);

            DateTime h1 = DateTime.Parse("2000/08/15T13:05:58Z");
            Console.WriteLine(h1);
        }
    }
}
