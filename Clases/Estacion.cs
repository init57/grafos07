using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    internal class Estacion
    {
        public string Nombre { get; set; }

        public List<(Estacion destino, int tiempo)> Vecinos { get; set; }

        public Estacion(string nombre)
        {
            Nombre = nombre.ToUpper();
            Vecinos = new List<(Estacion, int)>();
        }
    }
}
