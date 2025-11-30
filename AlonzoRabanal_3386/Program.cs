using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AR_Clases;

namespace AlonzoRabanal_3386
{
    public class Program
    {
        static void Main(string[] args)
        {
            // Crear grafo con 6 vértices
            AR_Grafo gf = new AR_Grafo(13);

            Console.WriteLine("\n--- Lista de Ciudades ---");
            gf.MostrarVertices();

            // Llenar matriz aleatoria 0-1
            gf.LlenarMatriz();
            Console.WriteLine("\n--- Matriz de Adyacencia ---");
            gf.MostrarMatriz();

            // Crear grafo con aristas según la matriz
            gf.CrearGrafo();

            Console.WriteLine("\n--- Distancia entre ciudades Adyacentes ---");
            gf.MostrarMatrizCostos();

            // Bucle infinito para Dijkstra
            while (true)
            {
                Console.WriteLine("\n--- Dijkstra ---");
                Console.Write("Ingrese ciudad origen: ");
                string origen = Console.ReadLine();
                Console.Write("Ingrese ciudad destino: ");
                string destino = Console.ReadLine();

                // Ejecutar Dijkstra y mostrar ruta óptima
                gf.dijkstra(origen, destino);

                Console.WriteLine("\n-------------------------------");
            }
        }
    }
}
