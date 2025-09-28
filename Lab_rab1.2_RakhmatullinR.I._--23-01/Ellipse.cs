using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab1._2_RakhmatullinR.I.___23_01
{

    public class Ellipse : ShapeBase
    {
        private double _semiMajorAxis;
        private double _semiMinorAxis;

 
        public double SemiMajorAxis
        {
            get => _semiMajorAxis;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Большая полуось должна быть положительным числом");
                _semiMajorAxis = value;
            }
        }


        public double SemiMinorAxis
        {
            get => _semiMinorAxis;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Малая полуось должна быть положительным числом");
                _semiMinorAxis = value;
            }
        }


        public Ellipse(double semiMajorAxis, double semiMinorAxis)
            : base("Эллипс") 
        {
            SemiMajorAxis = semiMajorAxis;
            SemiMinorAxis = semiMinorAxis;
        }


        public override double CalculateArea()
        {
            return Math.PI * SemiMajorAxis * SemiMinorAxis;
        }

        public override double CalculatePerimeter()
        {

            double h = Math.Pow((SemiMajorAxis - SemiMinorAxis) / (SemiMajorAxis + SemiMinorAxis), 2);
            return Math.PI * (SemiMajorAxis + SemiMinorAxis) * (1 + (3 * h) / (10 + Math.Sqrt(4 - 3 * h)));
        }


        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Большая полуось: {SemiMajorAxis}, Малая полуось: {SemiMinorAxis}");
        }
    }
}
