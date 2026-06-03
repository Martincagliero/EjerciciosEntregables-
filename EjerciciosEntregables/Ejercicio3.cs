using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosEntregables
{
    public abstract class Trabajador
    {
        public abstract void RealizarTarea();
    
    }

    public class Programador : Trabajador
    {
        public override void RealizarTarea()
        {
            Console.WriteLine("El programador escribe codigo en c#");
        }
    }
    //Error ejercicio 3: una solcuion es que el metodo debería ser abstracto para poder sobreescribirse.
    //Por ende la clase padre tambien pasa a ser abstarcta. Pero esto impide declarar implementaciones de ese metodo en la clase padre.
    //o agregar virtual para poder sobreescribir el metodo. 
}
