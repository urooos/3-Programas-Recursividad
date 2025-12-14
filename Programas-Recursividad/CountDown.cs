using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programas_Recursividad
{
    internal class CountDown
    {
        public string ConteoRecursivo(int n)
        {
            if(n == 0)
                return "";

            string resto = ConteoRecursivo(n - 1);

            return n + "\n" + resto;
        }

    }
}
