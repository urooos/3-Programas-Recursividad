using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Programas_Recursividad
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Elegir Programa (Por defecto se usa el numero 5 de base para todos) \n1- Contador Recursivo\n2- Factorial de un numero\n3- Contador hacia atras");
                int eleccion = int.Parse(Console.ReadLine());
                if (eleccion == 1)
                {
                    SumarRecursiva sumar = new SumarRecursiva();
                    int resultado = sumar.SumaRecursiva(5);
                    Console.WriteLine("El resultado de la suma recursiva es: " + resultado + "\nEnter para volver al menu");
                    Console.ReadLine();
                    continue;

                }
                else if (eleccion == 2)
                {
                    FactorialR factorial = new FactorialR();
                    int resultado = factorial.FactorialRecursivo(5);
                    Console.WriteLine("El factorial es: " + resultado + "\nEnter para volver al menu");
                    Console.ReadLine();
                    continue;
                }
                else if (eleccion == 3)
                {
                    CountDown contador = new CountDown();
                    string resultado = contador.ConteoRecursivo(5);
                    Console.WriteLine(resultado +"\nEnter para volver al menu");
                    Console.ReadLine();
                    continue;
                }

            }


        }
    }
}
