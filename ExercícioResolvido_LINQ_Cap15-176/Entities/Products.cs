using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExercícioResolvido_LINQ_Cap15_176.NewFolder
{
    internal class Products
    {
        public string Name { get; set; }
        public double Price { get; set; }

        public Products(string name, double price) 
        {
            Name = name;
            Price = price;
        }
    }
}
