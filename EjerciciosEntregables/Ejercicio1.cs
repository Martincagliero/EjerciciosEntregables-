namespace EjerciciosEntregables
{
    public class Vehiculo
    {
        public string Marca { get; set; }
        public Vehiculo(string marca)
        {
            Marca = marca;
        }

    }
    public class Auto : Vehiculo
    {
        public int puertas { get; set; }
        public Auto(string marca, int puertas) :base(marca)
        {
            Marca = marca;
            puertas = puertas;
        }
    }
    //falta el :base(marca) para declarar que hereda ese atributo de la clase padre. 

}
