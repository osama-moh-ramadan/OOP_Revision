using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Calculator calc = new Calculator();
            calc.add(5);
            calc.PrintResult();

            calc.multiply(5);
            calc.PrintResult();
            calc.add(50);
            calc.deviden(10);
            calc.PrintResult();
            calc.clear();
            calc.add(50);
            calc.deviden(10);
            calc.sub(2);
            calc.PrintResult();
        }
    }
}
