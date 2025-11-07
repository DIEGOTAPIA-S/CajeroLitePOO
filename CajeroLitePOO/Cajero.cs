using CajeroLitePOO.Clases;
using System.Collections.Generic;
using System;
using System.Linq;

namespace CajeroLitePOO.Clases
{
    public class Cajero
    {
        private List<Usuario> usuarios;
        private Usuario usuarioActual;

        public Cajero(List<Usuario> listaUsuarios)
        {
            usuarios = listaUsuarios;
        }

        public void IniciarSesion()
        {
            Console.Clear();
            Utilidades.MostrarEncabezado("💳 Bienvenido al CajeroLitePOO");

            Console.Write("Ingrese su ID de usuario: ");
            int id = Utilidades.LeerEntero();

            Console.Write("Ingrese su PIN: ");
            int pin = Utilidades.LeerEntero();

            usuarioActual = usuarios.FirstOrDefault(u => u.IdUsuario == id && u.ValidarAcceso(pin));

            if (usuarioActual != null)
            {
                Console.WriteLine($"\n✅ Bienvenido {usuarioActual.Nombre}!");
                MostrarMenu();
            }
            else
            {
                Console.WriteLine("\n❌ ID o PIN incorrectos.");
            }
        }

        private void MostrarMenu()
        {
            int opcion;
            do
            {
                Console.WriteLine("\n--- Menú Principal ---");
                Console.WriteLine("1. Consultar saldo");
                Console.WriteLine("2. Depositar");
                Console.WriteLine("3. Retirar");
                Console.WriteLine("4. Cambiar PIN");
                Console.WriteLine("5. Salir");
                Console.Write("Seleccione una opción: ");
                opcion = Utilidades.LeerEntero();

                switch (opcion)
                {
                    case 1:
                        usuarioActual.CuentaAsociada.ConsultarSaldo();
                        break;
                    case 2:
                        Console.Write("Ingrese monto a depositar: ");
                        decimal montoDep = Utilidades.LeerDecimal();
                        usuarioActual.CuentaAsociada.Depositar(montoDep);
                        break;
                    case 3:
                        Console.Write("Ingrese monto a retirar: ");
                        decimal montoRet = Utilidades.LeerDecimal();
                        usuarioActual.CuentaAsociada.Retirar(montoRet);
                        break;
                    case 4:
                        Console.Write("Ingrese PIN actual: ");
                        int pinActual = Utilidades.LeerEntero();
                        Console.Write("Ingrese nuevo PIN: ");
                        int nuevoPin = Utilidades.LeerEntero();
                        usuarioActual.CambiarPin(pinActual, nuevoPin);
                        break;
                    case 5:
                        Console.WriteLine("👋 Cerrando sesión...");
                        break;
                    default:
                        Console.WriteLine("❌ Opción inválida.");
                        break;
                }
            } while (opcion != 5);
        }
    }

}
