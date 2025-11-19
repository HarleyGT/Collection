using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TiposReferenciaValor
{
    public class Class
    {
        public string Name { get; set; }
        public double Preco { get; set; }
        public int Quantidade { get; set; }

        public Class(string name, double preco, int quantidade)
        {
            Name = name;
            Preco = preco;
            Quantidade = quantidade;
        }

        public override string ToString()
        {
            return "(" + Name + ", " + Preco + ", " + Quantidade + ")";
        }
    }
}
