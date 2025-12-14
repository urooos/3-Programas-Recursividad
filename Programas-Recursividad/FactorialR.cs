using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programas_Recursividad
{
    internal class FactorialR
    {
        public int FactorialRecursivo(int n)
        {
            if (n == 1) // Exit Condition
                return 1;

            return n * FactorialRecursivo(n - 1); // Recursive segment
        }

    }
}
