using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosEntregables
{
    public interface Inotificable

    {
        void EnviarMensaje(string texto);
        void Resetear();

    }
    public class CorreoElectronico : Inotificable
    {
        public void EnviarMensaje(string texto)
        {
            Console.WriteLine("$Enviando mail: {texto}");
        }
        public void Resetear()
        {
            Console.WriteLine("correo reseteado");
        }
    }
}

//el error que observo es que la clase correo, que implementa la interfaz Inotificable, al implementarla firma el contrato de 
//utilizar todos sus metodos, y en este caso, Resetear no lo estaba implementando.
