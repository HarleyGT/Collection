using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DesafioMetodosAbstratos_Cap09.Entities
{
    internal class Corporation : Taxpayer
    {
        public int WorkerQuant { get; set; }
        public Corporation(string name, double income, int workerQuant) : base(name, income)
        {
            WorkerQuant = workerQuant;
        }


        public override double Tax()
        {
            if (WorkerQuant > 10)
            {
                return Income * 0.14;
            }
            else
            {
                return Income * 0.16;
            }
        }
    }
}
