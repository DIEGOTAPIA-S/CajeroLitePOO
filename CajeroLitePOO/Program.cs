using CajeroLitePOO.Clases;
using System.Collections.Generic;
using System;

namespace CajeroLitePOO
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear algunos usuarios de ejemplo
            var cuenta1 = new Cuenta(1000);
            var usuario1 = new Usuario(1, "Ana López", 1234, cuenta1);

            var cuenta2 = new Cuenta(500);
            var usuario2 = new Usuario(2, "Carlos Ruiz", 5678, cuenta2);

            var usuarios = new List<Usuario> { usuario1, usuario2 };

            // Crear cajero e iniciar sesión
            Cajero cajero = new Cajero(usuarios);
            cajero.IniciarSesion();

            Console.WriteLine("\nGracias por usar CajeroLitePOO 💙");
        }
    }
}
