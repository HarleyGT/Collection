using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetodosAbstratos_Cap09.Entities.Enums;

namespace MetodosAbstratos_Cap09.Entities
{
    abstract class Shape
    {
        public Paint Paint { get; set; }

        public Shape(Paint paint)
        {
            Paint = paint;
        }

        public abstract double Area();
    }
}
