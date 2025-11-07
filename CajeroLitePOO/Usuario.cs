using System;

namespace CajeroLitePOO.Clases
{
    public class Usuario
    {
        public int IdUsuario { get; private set; }
        public string Nombre { get; set; }
        public int Pin { get; private set; }
        public Cuenta CuentaAsociada { get; set; }

        public Usuario(int idUsuario, string nombre, int pin, Cuenta cuenta)
        {
            IdUsuario = idUsuario;
            Nombre = nombre;
            Pin = pin;
            CuentaAsociada = cuenta;
        }

        public bool ValidarAcceso(int pinIngresado)
        {
            return Pin == pinIngresado;
        }

        public void CambiarPin(int pinActual, int nuevoPin)
        {
            if (pinActual == Pin)
                Pin = nuevoPin;
            else
                Console.WriteLine("❌ El PIN actual no es correcto.");
        }
    }
}
