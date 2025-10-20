using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horasha
{
    internal class Rectangle: Shape
    {
        private double length;
        private double width;
        public double Width
        {
            get { return width; }
            set { if (value <= 0)

                    throw new ArgumentOutOfRangeException();
                width = value;
            }
        }
        public double Length
        {
            get { return length; }
            set { if (value <= 0)
                    throw new ArgumentOutOfRangeException();
                length = value;
            }
        }
        public Rectangle(int length, int width): base("Rectangle")
        {
            Width = width;
            Width = length;

        }
        public override double CalculateArea()
        {
            return Length*Width;
        }
        public override double CalculatePerimeter()
        {
            return 2 * (Length + Width);
        }
        
    }
}
