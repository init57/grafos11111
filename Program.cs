using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Claases;

namespace EmpresaMensajeria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GrafoMensajeria grafo = new GrafoMensajeria();
            int opcion;

            do
            {
                Console.WriteLine("\n===== MENU RED DE MENSAJERIA =====");
                Console.WriteLine("1. Mostrar grafo (mapa de la red)");
                Console.WriteLine("2. Mostrar conexiones de un centro");
                Console.WriteLine("3. Mostrar matriz de costos");
                Console.WriteLine("4. Calcular rutas más rápidas desde un centro (Dijkstra)");
                Console.WriteLine("5. Salir");
                Console.Write("Opción: ");
                opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        grafo.MostrarGrafo();
                        break;

                    case 2:
                        Console.Write("Centro: ");
                        string centro = Console.ReadLine();
                        grafo.MostrarConexiones(centro);
                        break;

                    case 3:
                        grafo.MostrarMatrizCostos();
                        break;

                    case 4:
                        Console.Write("Centro de origen (ej. ALMACEN CENTRAL): ");
                        string origenD = Console.ReadLine();
                        Console.Write("Centro de destino (ej. ALMACEN CENTRAL): ");
                        string destinob = Console.ReadLine();
                        grafo.CalcularRutaMinima(origenD,destinob);
                        break;

                    case 5:
                        Console.WriteLine("Saliendo...");
                        break;

                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }

            } while (opcion != 5);
        }
    }
}
