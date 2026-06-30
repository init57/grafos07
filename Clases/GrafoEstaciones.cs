using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class GrafoEstaciones
    {
        private List<Estacion> estaciones;

        public GrafoEstaciones()
        {
            estaciones = new List<Estacion>();
        }

        private Estacion BuscarEstacion(string nombre)
        {
            return estaciones.Find(e => e.Nombre == nombre.ToUpper());
        }

        public void AgregarEstacion(string nombre)
        {
            if (BuscarEstacion(nombre) != null)
            {
                Console.WriteLine("La estación ya existe.");
                return;
            }

            estaciones.Add(new Estacion(nombre));
            Console.WriteLine("Estación agregada.");
        }

        public void Conectar(string origen, string destino, int tiempo)
        {
            Estacion e1 = BuscarEstacion(origen);
            Estacion e2 = BuscarEstacion(destino);

            if (e1 == null || e2 == null)
            {
                Console.WriteLine("Una de las estaciones no existe.");
                return;
            }

            e1.Vecinos.Add((e2, tiempo));
            e2.Vecinos.Add((e1, tiempo));

            Console.WriteLine("Conexión creada.");
        }

        public void Mostrar()
        {
            Console.WriteLine("\n MAPA DE LA RED DE METRO:\n");

            foreach (var e in estaciones)
            {
                Console.Write($" {e.Nombre} -> ");

                foreach (var v in e.Vecinos)
                {
                    Console.Write($"({v.destino.Nombre}, {v.tiempo} min) ");
                }

                Console.WriteLine();
            }
        }

        public void MostrarRutas(string nombre)
        {
            Estacion e = BuscarEstacion(nombre);

            if (e == null)
            {
                Console.WriteLine("Estación no encontrada.");
                return;
            }

            Console.WriteLine($"\n Rutas desde {e.Nombre}:");

            foreach (var v in e.Vecinos)
            {
                Console.WriteLine($"- hacia {v.destino.Nombre}: {v.tiempo} min");
            }
        }

        public void CalcularRutaMasCorta(string origen, string destino)
        {
            Estacion inicio = BuscarEstacion(origen);
            Estacion fin = BuscarEstacion(destino);

            if (inicio == null || fin == null)
            {
                Console.WriteLine("Una de las estaciones no existe.");
                return;
            }

            // Inicializar distancias y predecesores
            var distancias = new Dictionary<Estacion, int>();
            var previos = new Dictionary<Estacion, Estacion>();
            var visitados = new HashSet<Estacion>();

            foreach (var e in estaciones)
                distancias[e] = int.MaxValue;

            distancias[inicio] = 0;

            var pendientes = new List<Estacion>(estaciones);

            while (pendientes.Count > 0)
            {
                // Nodo no visitado con menor distancia
                Estacion actual = pendientes.OrderBy(e => distancias[e]).First();
                pendientes.Remove(actual);

                if (distancias[actual] == int.MaxValue) break; // resto inalcanzable
                visitados.Add(actual);

                if (actual == fin) break; // ya llegamos al destino

                foreach (var (vecino, tiempo) in actual.Vecinos)
                {
                    if (visitados.Contains(vecino)) continue;

                    int nuevaDistancia = distancias[actual] + tiempo;
                    if (nuevaDistancia < distancias[vecino])
                    {
                        distancias[vecino] = nuevaDistancia;
                        previos[vecino] = actual;
                    }
                }
            }

            if (distancias[fin] == int.MaxValue)
            {
                Console.WriteLine($"\nNo hay ruta disponible entre {inicio.Nombre} y {fin.Nombre}.");
                return;
            }

            // Reconstruir ruta
            var ruta = new List<string>();
            Estacion nodo = fin;

            while (nodo != inicio)
            {
                ruta.Add(nodo.Nombre);
                if (!previos.ContainsKey(nodo)) break;
                nodo = previos[nodo];
            }
            ruta.Add(inicio.Nombre);
            ruta.Reverse();

            Console.WriteLine("\nRuta más rápida: " + string.Join(" -> ", ruta));
            Console.WriteLine($"Tiempo total: {distancias[fin]} minutos");
        }
    }
}
