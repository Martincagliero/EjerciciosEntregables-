using System;
using System.Collections.Generic;
using System.Text;

namespace EjerciciosEntregables
{
    public class Calculadora
    
    {
        public int SumarEnteros(int a , int b)
        {
            return a + b;
        }

        public double sumarConDecimales(double x, double y)
        {
            return x + y;
        }
    }
    //el error es que define 2 metodos con nombres iguales, por lo que hay que redefinir el nombre de uno. Eso por un lado y por otra parte
    // debemos definir el tipo de dato en el parametro, cambiar int por double en el segundo metodo.
}
