using System;

namespace Depreciacion_Saldo_Decreciente
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Variables para almacenar el valor del activo, la tasa de depreciación y los años de vida útil;
            decimal V;  //Valor del activo
            decimal d;  //Tasa de depreciación del activo
            int t;  //Años de vida útil del activo

            Console.WriteLine("Ingrese el valor del activo"); //Validando valor del activo
            while (!decimal.TryParse(Console.ReadLine(), out V)) {
                Console.WriteLine("Ingrese un valor decimal válido para el valor del activo.");
            }

            Console.WriteLine("Ingrese el valor de la tasa de depresiación en %");  //Validando tasa de depresiación
            while (!decimal.TryParse(Console.ReadLine(), out d))
            {
                Console.WriteLine("Ingrese un valor decimal valido para la tasa de depresiación");
            }
            
            Console.WriteLine("Ingrese los años de vida útil del activo"); //Validando los años de vida útil.
            while (!int.TryParse(Console.ReadLine(), out t))
            {
                Console.WriteLine("Ingrese un valor entero positivo para los años de vida útil del activo ");
            }
            if (t < 0) //Validando que los años de vida útil no sean negativos.
            {
                Console.WriteLine("Los años de vida útil no pueden ser negativos. Por favor, ingrese un valor entero positivo.");
                return;
            }

            Console.WriteLine("");
            Console.WriteLine($"El valor actual del activo es: ${Valoractual(V, d, t):F2}");
        }

        public static decimal Valoractual(decimal V, decimal d, int t)
        {
            if (t == 0) //Caso base
            {
                return V;
            }
            //Caso recursivo
            decimal r = 1 - (d/ 100);
            return Valoractual(V, d, t - 1) * r;
            

        }
    }
}