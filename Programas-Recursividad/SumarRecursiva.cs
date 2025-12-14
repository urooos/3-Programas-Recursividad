using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programas_Recursividad
{
    internal class SumarRecursiva
    {
        public int SumaRecursiva(int n)
        {
            if (n == 0) 
                return 0;

            return n + SumaRecursiva(n - 1); 
        }

    }
}
