using System;

namespace CajeroLitePOO.Clases
{
    public class Cuenta
    {
        public decimal Saldo { get; private set; }

        public Cuenta(decimal saldoInicial = 0)
        {
            Saldo = saldoInicial;
        }

        public void Depositar(decimal monto)
        {
            if (monto > 0)
            {
                Saldo += monto;
                Console.WriteLine($"Depósito exitoso. Nuevo saldo: {Saldo:C}");
            }
            else
            {
                Console.WriteLine("El monto a depositar debe ser positivo.");
            }
        }

        public void Retirar(decimal monto)
        {
            if (monto <= 0)
            {
                Console.WriteLine("El monto debe ser mayor a cero.");
            }
            else if (monto > Saldo)
            {
                Console.WriteLine("Fondos insuficientes.");
            }
            else
            {
                Saldo -= monto;
                Console.WriteLine($"Retiro exitoso. Nuevo saldo: {Saldo:C}");
            }
        }

        public void ConsultarSaldo()
        {
            Console.WriteLine($"Saldo actual: {Saldo:C}");
        }
    }
}
