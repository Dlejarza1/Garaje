using System
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Garaje.Clases
{
    internal class Garaje
    {
        //atributos
        public int numeroGaraje;
        public string descripcion;
        public int capacidadEspacios;
        public int espaciosOcupados;

        //constructor
        public Garaje(int numeroGaraje, string descripcion, int capacidadEspacios, int espaciosOcupados)
        { 
            this.numeroGaraje = numeroGaraje;
            this.descripcion = descripcion;
            this.capacidadEspacios = capacidadEspacios;
            this.capacidadEspacios = espaciosOcupados;
        }

        //retornar el num de espacios disponibles.
        public int ObtenerEspaciosDisponibles()
        {
            return capacidadEspacios - espaciosOcupados;
        }

        //actualizar los espacios ocupados
        public void ActualizarEspaciosOcupados(int espaciosSolicitados)
        {
            espaciosOcupados += espaciosSolicitados;
        }
    }
}
