using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Horasha
{
    internal class Circle
    {
        private double radius;
        public double Radius
        {
            get { return radius; } 
            set { if (radius<=0) throw new ArgumentOutOfRangeException
                        radius = value;
                        }
        }
    }
}
