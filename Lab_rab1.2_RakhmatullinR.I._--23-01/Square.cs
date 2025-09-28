using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab1._2_RakhmatullinR.I.___23_01
{
    public class Square : ShapeBase
    {
        private double _sideLength;

        public double SideLength
        {
            get => _sideLength;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Длина стороны должна быть положительным числом");
                _sideLength = value;
            }
        }

        public Square(double sideLength)
            : base("Квадрат")
        {
            SideLength = sideLength;
        }

        public override double CalculateArea()
        {
            return SideLength * SideLength;
        }

        public override double CalculatePerimeter()
        {
            return 4 * SideLength;
        }

        public string GetDescription()
        {
            return $"Квадрат со стороной {SideLength}";
        }

        public override string ToString()
        {
            return $"Квадрат: сторона = {SideLength}, площадь = {CalculateArea()}, периметр = {CalculatePerimeter()}";
        }
    }
}