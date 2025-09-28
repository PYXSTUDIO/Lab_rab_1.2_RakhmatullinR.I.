using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_rab1._2_RakhmatullinR.I.___23_01
{
    public interface IShape
    {


        double CalculateArea();

        double CalculatePerimeter();

        string Name { get; }


    }
}
