//EJEMPLO DE USO DE CLASES Y OBJETOS
using System;
//POO- CLASE VEHÍCULO
public class Vehiculo
{
    //ATRIBUTOS
    private string _marca;
    private string _modelo;
    private int _anio;
    //constructor
    public Vehiculo(string marca, string modelo, int anio)
    {
        _marca = marca;
        _modelo = modelo;
        _anio = anio;
    }
    //Acceder a los atributos
    public string marca
    {
        get => _marca;
        set => _marca = value;
    }
    public string modelo
    {
        get => _modelo;
        set => _modelo = value;
    }
    public int anio
    {
        get => _anio;
        set
        {
            if (value > 1990 && value <= DateTime.Now.Year)
            {
                _anio = value;
            }
            else
            {
                Console.WriteLine("Año no válido. El primer vehículo fue creado en 1990.");
            }
        }
    }
    public void mostrarInfo()
    {
        Console.WriteLine($"Marca: {_marca}, Modelo: {_modelo}, Año: {_anio}");
    }

}
//ejemplo de uso de la clase Vehiculo
public class Program
{
    public static void Main(string[] args)
    {
        //Crear un objeto de la clase Vehiculo
        Vehiculo miCoche = new Vehiculo("Toyota", "Corolla", 2020);
        //Mostrar la información del vehículo
        miCoche.mostrarInfo();
        //Modificar el año del vehículo
        miCoche.anio = 2021;
        //Mostrar la información actualizada del vehículo
        miCoche.mostrarInfo();
        //Intentar establecer un año no válido
        miCoche.anio = 1800; // Debería mostrar un mensaje de error
    }
}