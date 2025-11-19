using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExFix_04_48
{
    internal class ConversorDeMoeda
    {
        static double Iof = 6;

        public static double ConversaoDolReal(double Cot, double Dol)
        {
            double valReais;
            Dol += Dol * (Iof / 100);
            valReais = Cot * Dol;

            return valReais;
        }

    }
}
