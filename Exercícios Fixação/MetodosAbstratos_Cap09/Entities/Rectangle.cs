using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MetodosAbstratos_Cap09.Entities;
using MetodosAbstratos_Cap09.Entities.Enums;

namespace MetodosAbstratos_Cap09.Entities
{
    internal class Rectangle : Shape 
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(double width, double height, Paint paint) : base(paint)
        {
            Width = width;
            Height = height;
        }
        public override double Area()
        {
            return Width * Height;
        }

    }
}
