using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace ProyectoMetro
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GrafoEstaciones grafo = new GrafoEstaciones();
            int opcion;

            do
            {
                Console.WriteLine("\n===== MENU GRAFO METRO =====");
                Console.WriteLine("1. Agregar estación");
                Console.WriteLine("2. Conectar estaciones");
                Console.WriteLine("3. Mostrar mapa");
                Console.WriteLine("4. Mostrar rutas de una estación");
                Console.WriteLine("5. Calcular ruta más corta (Dijkstra)");
                Console.WriteLine("6. Salir");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        Console.Write("Nombre estación: ");
                        string c1 = Console.ReadLine();
                        grafo.AgregarEstacion(c1);
                        break;

                    case 2:
                        Console.Write("Estación origen: ");
                        string origen = Console.ReadLine();

                        Console.Write("Estación destino: ");
                        string destino = Console.ReadLine();

                        Console.Write("Tiempo (min): ");
                        int tiempo = int.Parse(Console.ReadLine());

                        grafo.Conectar(origen, destino, tiempo);
                        break;

                    case 3:
                        grafo.Mostrar();
                        break;

                    case 4:
                        Console.Write("Estación: ");
                        string estacion = Console.ReadLine();
                        grafo.MostrarRutas(estacion);
                        break;

                    case 5:
                        Console.Write("Estación origen: ");
                        string origenD = Console.ReadLine();

                        Console.Write("Estación destino: ");
                        string destinoD = Console.ReadLine();

                        grafo.CalcularRutaMasCorta(origenD, destinoD);
                        break;

                    case 6:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 6);
        }
    }
}
