using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ExerSec08.Entities.Enums;

namespace ExerSec08.Entities
{
    internal class Department
    {
        public string NameDepart { get; set; }

        public Department(string nameDepart)
        {
            NameDepart = nameDepart;
        }
    }
}
