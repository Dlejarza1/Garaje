using System;
using Garaje.Clases;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garaje
{
    class Program
    {
        static void Main(string[] args)
        {
            // Crear una instancia de la clase Garaje
            Garaje miGaraje = new Garaje (1, "Garaje principal", 50, 20);

            // Mostrar el número de espacios disponibles
            Console.WriteLine($"Espacios disponibles al inicio: {miGaraje.ObtenerEspaciosDisponibles()}");

            // Actualizar los espacios ocupados
            miGaraje.ActualizarEspaciosOcupados(5);

            // Mostrar el nuevo número de espacios disponibles
            Console.WriteLine($"Espacios disponibles después de ocupar 5 más: {miGaraje.ObtenerEspaciosDisponibles()}");

            // Pausar la consola
            Console.ReadLine();
        }
    }
}


