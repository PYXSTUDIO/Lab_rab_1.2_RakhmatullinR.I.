using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab1._2_RakhmatullinR.I.___23_01
{ 
    public class Trapezoid : ShapeBase
    {
        private double _base1;
        private double _base2;
        private double _height;
        private double _side1;
        private double _side2;

        public double Base1
        {
            get => _base1;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Основание должно быть положительным числом");
                _base1 = value;
            }
        }

        public double Base2
        {
            get => _base2;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Основание должно быть положительным числом");
                _base2 = value;
            }
        }

        public double Height
        {
            get => _height;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Высота должна быть положительным числом");
                _height = value;
            }
        }

        public Trapezoid(double base1, double base2, double height)
            : base("Трапеция")
        {
            Base1 = base1;
            Base2 = base2;
            Height = height;

            double difference = Math.Abs(Base1 - Base2) / 2;
            _side1 = Math.Sqrt(Height * Height + difference * difference);
            _side2 = _side1;
        }

        public override double CalculateArea()
        {
            return (Base1 + Base2) * Height / 2;
        }

        public override double CalculatePerimeter()
        {
            return Base1 + Base2 + _side1 + _side2;
        }
    }
}