using System;

namespace CajeroLitePOO.Clases
{
    public static class Utilidades
    {
        public static void MostrarEncabezado(string titulo)
        {
            Console.WriteLine("==============================");
            Console.WriteLine(titulo);
            Console.WriteLine("==============================");
        }

        public static int LeerEntero()
        {
            int valor;
            while (!int.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Entrada inválida. Ingrese un número entero: ");
            }
            return valor;
        }

        public static decimal LeerDecimal()
        {
            decimal valor;
            while (!decimal.TryParse(Console.ReadLine(), out valor))
            {
                Console.Write("Entrada inválida. Ingrese un valor numérico: ");
            }
            return valor;
        }
    }
}
