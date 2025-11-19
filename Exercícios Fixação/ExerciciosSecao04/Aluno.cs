using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExerciciosSecao04
{
    internal class Aluno
    {
        public string Nome;
        public double Nota1, Nota2, Nota3;
        double notasfinais;

        public double SomaNotas()
        {
            return Nota1 + Nota2 + Nota3;
        }

        public string Avaliacao()
        {
            if (SomaNotas() >= 60) {
                return "APROVADO";
            }
            else
            {
                double faltoso = 60 - SomaNotas();
                return "REPROVADO \nFALTARAM " + faltoso.ToString("F2", CultureInfo.InvariantCulture) + " PONTOS";
            }
        }
    }
}
