using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab1._2_RakhmatullinR.I.___23_01
{
        public abstract class ShapeBase : IShape
        {
            private string _name;

            public string Name
            {
                get => _name;
                protected set => _name = value ?? throw new ArgumentNullException(nameof(value));
            }

            protected ShapeBase(string name)
            {
                Name = name;
                Console.WriteLine($"Вызван конструктор базового класса для {name}");
            }

            public abstract double CalculateArea();

            public virtual double CalculatePerimeter()
            {
                return 0;
            }

            public virtual void DisplayInfo()
            {
                Console.WriteLine($"Фигура: {Name}");
            }
        }
    }
