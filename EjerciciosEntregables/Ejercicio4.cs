using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosEntregables
{
    public class Termometro
    {
        public double Temperatura { get; private set; }  //private set nos permite que solo la propia clase puede cambiar la temp.

        public Termometro()
        {
            Temperatura = 20.0;
        }

        public void Actualizar(double lecturaSensor)
        {
            if (lecturaSensor >= -50.0 && lecturaSensor <= 100.0)
            {
                Temperatura = lecturaSensor;
            }
            else
            {
                Console.WriteLine("Error: lectura extrema ignorada");
            }
        }
    }
}


//la solución seria como nombré arriba, poner el setter como privado asi solo se puede acceder desde esa clase. 
//de esta manera, nos obliga a que si o si se deba validar la temperatura y pasar por el metodo actualizar, 
//por que si ocurre el caso de las ultimas lineas del enunciado, al poder manipular .temperatura , puede modificarla sin pasar
//por el sensor