using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace DesafioMetodosAbstratos_Cap09.Entities
{
    abstract  class Taxpayer
    {
        public string Name { get; set; }
        public double Income { get; set; }

        protected Taxpayer(string name, double income)
        {
            Name = name;
            Income = income;
        }
        public abstract double Tax();

        public override string ToString()
        {
            return Name + ": $ " + Tax().ToString("F2", CultureInfo.InvariantCulture);
        }
    }
}
