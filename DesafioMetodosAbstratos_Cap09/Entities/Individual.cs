using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioMetodosAbstratos_Cap09.Entities
{
    internal class Individual : Taxpayer
    {
        public double HealthCost { get; set; }

        public Individual(string name, double income, double healthCost) :base(name, income)
        {
            HealthCost = healthCost;
        }

        public override double Tax()
        {
            if(Income < 20000.00)
            {
                return Income * 0.15 - HealthCost * 0.5;
            }
            else
            {
                return Income * 0.25 - HealthCost * 0.5;
            }
        }
    }
}
