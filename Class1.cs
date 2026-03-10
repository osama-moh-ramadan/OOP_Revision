using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator_oop
{
    internal class Calculator
    {

        public int result = 0;
        public void PrintResult()
        {
            Console.WriteLine("The result is: " + result);
        }
        public void clear()
        {
            result = 0;
        }
        public int add(int num)
        {
            result = result + num;
            return result;
        }
        public int deviden(int num)
        {
            if (num == 0)
            {
                Console.WriteLine("U can not devide by Zero");
                return result;
            }
            else
            {

                result = result / num;
                return result;
            }
        }
        public int sub(int num)
        {
            result = result - num;
            return result;
        }
        public int multiply(int num)
        {
            result = result * num;
            return result;
        }
    }
}
