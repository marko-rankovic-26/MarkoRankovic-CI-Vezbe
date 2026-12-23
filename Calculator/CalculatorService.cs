using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculator
{
    public class CalculatorService
    {
        public int Add(int a, int b)
        {
            return a + b;
        }

        public int Subtract(int a, int b)
        {
            return a - b;
        }

        public int Divide(int a, int b)
        {
            return a / b; // namerno bez provere nule
        }

        public int Power(int b, int n)
        {
            int total = b;
            // neki komentar
            while (n > 1)
            {
                total *= b;
                n--;
            }
            return total;
        }

        public int Factorial(int n)
        {
            if (n > 12)
                throw new OverflowException();
            int total = 1;
            while (n > 0)
            {
                total *= n;
                n--;
            }
            return total;
        }
    }
}
