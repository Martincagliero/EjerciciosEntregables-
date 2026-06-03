using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosEntregables
{
    public class Motor

    {
        public void Encender()
        {
            Console.WriteLine("Encendido");
        }
    }

    public class Coche
    {
        public Motor MotorDelCoche { get; set; }

        public Coche()
        {
            MotorDelCoche = new Motor();
        }

        public void Arrancar()
        {
            MotorDelCoche.Encender();
        }


    }
}
//se debe crear un constructor del coche que dentro cree un objeto de Motor, para poder utilizar el metodo encender luego. 


