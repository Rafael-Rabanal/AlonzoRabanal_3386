using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AR_Clases.AR_ListaSimple;

namespace AR_Clases
{
    public class AR_Grafo
    {
        public AR_Vertice lista_primero = null;
        public int[,] ma;
        public int cantidadVertices = 0;

        // Constructor que inicializa la matriz y agrega las 13 provincias
        public AR_Grafo(int c)
        {
            ma = new int[c, c];
            InsertarVertice("Cajamarca");
            InsertarVertice("Cajabamba");
            InsertarVertice("Celendín");
            InsertarVertice("Chota");
            InsertarVertice("Contumazá");
            InsertarVertice("Cutervo");
            InsertarVertice("Hualgayoc");
            InsertarVertice("Jaén");
            InsertarVertice("San Ignacio");
            InsertarVertice("San Marcos");
            InsertarVertice("San Miguel");
            InsertarVertice("San Pablo");
            InsertarVertice("Santa Cruz");
        }
        //insertar
        public void InsertarVertice(string v)
        {
            //1. Crear espacio de memoria
            AR_Vertice nuevo = new AR_Vertice();
            nuevo.dato = v;

            //caso 1: lista vacia
            if (lista_primero == null)
            {
                lista_primero = nuevo;
            }
            else
            {
                //caso 2: lista no esta vacia
                //ubicar al ultimo
                AR_Vertice temp = lista_primero;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                //temp=ultimo
                temp.sig = nuevo;
            }
            cantidadVertices++;
        }
        //mostrar la lista de ciudades
        public void MostrarVertices()
        {
            AR_Vertice temp = lista_primero;
            while (temp != null)
            {
                Console.Write(temp.dato + ", ");
                temp = temp.sig;
            }
        }
        // Asignacion de adyacencia
        public void LlenarMatriz()
        {
            // Cajamarca [0]
            ma[0, 3] = 1;
            ma[0, 6] = 1;
            ma[0, 10] = 1;
            ma[0, 11] = 1;
            ma[0, 12] = 1;
            ma[0, 4] = 1;
            ma[0, 9] = 1;

            // Cajabamba [1]
            ma[1, 9] = 1;
            ma[1, 2] = 1;
            ma[1, 10] = 1;
            ma[1, 11] = 1;
            ma[1, 0] = 1;
            ma[1, 4] = 1;

            // Celendín [2]
            ma[2, 9] = 1;
            ma[2, 1] = 1;
            ma[2, 0] = 1;
            ma[2, 3] = 1;
            ma[2, 6] = 1; 
            ma[2, 10] = 1;

            // Chota [3]
            ma[3, 0] = 1;
            ma[3, 5] = 1;
            ma[3, 10] = 1;
            ma[3, 6] = 1;
            ma[3, 2] = 1;
            ma[3, 7] = 1;

            // Contumazá [4]
            ma[4, 10] = 1;
            ma[4, 11] = 1;
            ma[4, 12] = 1;
            ma[4, 0] = 1;
            ma[4, 1] = 1;
            ma[4, 9] = 1;

            // Cutervo [5]
            ma[5, 3] = 1;
            ma[5, 7] = 1;
            ma[5, 8] = 1;
            ma[5, 6] = 1;
            ma[5, 2] = 1;

            // Hualgayoc [6]
            ma[6, 0] = 1;
            ma[6, 3] = 1;
            ma[6, 2] = 1;
            ma[6, 5] = 1;
            ma[6, 10] = 1;
            ma[6, 9] = 1;

            // Jaén [7]
            ma[7, 5] = 1;
            ma[7, 8] = 1; 
            ma[7, 3] = 1;
            ma[7, 6] = 1;
            ma[7, 10] = 1;

            // San Ignacio [8]
            ma[8, 7] = 1;
            ma[8, 5] = 1;
            ma[8, 3] = 1;
            ma[8, 6] = 1; 
            ma[8, 10] = 1;

            // San Marcos [9]
            ma[9, 1] = 1;
            ma[9, 2] = 1;
            ma[9, 4] = 1;
            ma[9, 0] = 1;
            ma[9, 6] = 1;
            ma[9, 11] = 1;

            // San Miguel [10]
            ma[10, 0] = 1;
            ma[10, 3] = 1;
            ma[10, 4] = 1;
            ma[10, 1] = 1;
            ma[10, 2] = 1;
            ma[10, 7] = 1;
            ma[10, 8] = 1; 

            // San Pablo [11]
            ma[11, 0] = 1;
            ma[11, 4] = 1;
            ma[11, 1] = 1; 
            ma[11, 9] = 1;
            ma[11, 12] = 1;

            // Santa Cruz [12]
            ma[12, 0] = 1;
            ma[12, 4] = 1;
            ma[12, 11] = 1; 
            ma[12, 10] = 1;
            ma[12, 9] = 1;

        }
        //Muestra matriz de adyacencia
        public void MostrarMatriz()
        {
            for (int i = 0; i < ma.GetLength(0); i++)
            {
                for (int j = 0; j < ma.GetLength(1); j++)
                {
                    if (ma[i, j] == 1)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.Write(ma[i, j] + "\t");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.Write(ma[i, j] + "\t");
                    }
                }
                Console.WriteLine();
            }
        }
        
        //Asignacion de distancia
        public void CrearGrafo()
        {
            AR_Vertice[] v = new AR_Vertice[13];
            AR_Vertice temp = lista_primero;
            int i = 0;

            // Guardar los vértices en un arreglo para acceso por índice
            while (temp != null)
            {
                v[i++] = temp;
                temp = temp.sig;
            }

            // Cajamarca [0]
            v[0].InsertarArista(v[3], 54);
            v[0].InsertarArista(v[4], 36);
            v[0].InsertarArista(v[6], 93);
            v[0].InsertarArista(v[9], 91);
            v[0].InsertarArista(v[10], 15);
            v[0].InsertarArista(v[11], 51);
            v[0].InsertarArista(v[12], 63);

            // Cajabamba [1]
            v[1].InsertarArista(v[0], 69);
            v[1].InsertarArista(v[2], 72);
            v[1].InsertarArista(v[4], 6);
            v[1].InsertarArista(v[9], 95);
            v[1].InsertarArista(v[10], 15);
            v[1].InsertarArista(v[11], 43);

            // Celendín [2]
            v[2].InsertarArista(v[0], 57);
            v[2].InsertarArista(v[1], 35);
            v[2].InsertarArista(v[3], 80);
            v[2].InsertarArista(v[6], 70);
            v[2].InsertarArista(v[9], 26);
            v[2].InsertarArista(v[10], 91);

            // Chota [3]
            v[3].InsertarArista(v[0], 99);
            v[3].InsertarArista(v[2], 42);
            v[3].InsertarArista(v[5], 44);
            v[3].InsertarArista(v[6], 79);
            v[3].InsertarArista(v[7], 93);
            v[3].InsertarArista(v[10], 75);

            // Contumazá [4]
            v[4].InsertarArista(v[0], 19);
            v[4].InsertarArista(v[1], 79);
            v[4].InsertarArista(v[9], 21);
            v[4].InsertarArista(v[10], 83);
            v[4].InsertarArista(v[11], 74);
            v[4].InsertarArista(v[12], 82); 

            // Cutervo [5]
            v[5].InsertarArista(v[2], 57);
            v[5].InsertarArista(v[3], 65);
            v[5].InsertarArista(v[6], 28);
            v[5].InsertarArista(v[7], 58);
            v[5].InsertarArista(v[8], 91);

            // Hualgayoc [6]
            v[6].InsertarArista(v[0], 62);
            v[6].InsertarArista(v[2], 70);
            v[6].InsertarArista(v[3], 17);
            v[6].InsertarArista(v[5], 10);
            v[6].InsertarArista(v[9], 25);
            v[6].InsertarArista(v[10], 84);

            // Jaén [7]
            v[7].InsertarArista(v[3], 73);
            v[7].InsertarArista(v[5], 79);
            v[7].InsertarArista(v[6], 53);
            v[7].InsertarArista(v[8], 41);
            v[7].InsertarArista(v[10], 60);

            // San Ignacio [8]
            v[8].InsertarArista(v[3], 15);
            v[8].InsertarArista(v[5], 20);
            v[8].InsertarArista(v[6], 27);
            v[8].InsertarArista(v[7], 50);
            v[8].InsertarArista(v[10], 45);

            // San Marcos [9]
            v[9].InsertarArista(v[0], 79);
            v[9].InsertarArista(v[1], 18);
            v[9].InsertarArista(v[2], 81); 
            v[9].InsertarArista(v[4], 9);
            v[9].InsertarArista(v[6], 56);
            v[9].InsertarArista(v[11], 3);

            // San Miguel [10]
            v[10].InsertarArista(v[0], 16);
            v[10].InsertarArista(v[1], 13);
            v[10].InsertarArista(v[2], 72);
            v[10].InsertarArista(v[3], 15);
            v[10].InsertarArista(v[4], 85);
            v[10].InsertarArista(v[7], 97);
            v[10].InsertarArista(v[8], 18);

            // San Pablo [11]
            v[11].InsertarArista(v[0], 37);
            v[11].InsertarArista(v[1], 49);
            v[11].InsertarArista(v[4], 15); 
            v[11].InsertarArista(v[9], 47);
            v[11].InsertarArista(v[12], 44);

            // Santa Cruz [12]
            v[12].InsertarArista(v[0], 18);
            v[12].InsertarArista(v[4], 7);
            v[12].InsertarArista(v[9], 25);
            v[12].InsertarArista(v[10], 81);
            v[12].InsertarArista(v[11], 97);
        }

        //Busca según dato pedido en consola
        public AR_Vertice buscar(string dato)
        {
            AR_Vertice tem = lista_primero;
            while (tem != null)
            {
                // Comparación ignorando mayúsculas/minúsculas
                if (tem.dato.Equals(dato, StringComparison.OrdinalIgnoreCase))
                {
                    return tem;
                }
                tem = tem.sig;
            }
            return null;
        }

        //Algoritmo
        public void dijkstra(string origen, string destino)
        {
            AR_Vertice Vorigen = buscar(origen);
            AR_Vertice Vdestino = buscar(destino);

            if (Vorigen == null || Vdestino == null)
            {
                Console.WriteLine("Vertice Origen o Destino NO EXISTE");
                return;
            }

            // Listas auxiliares
            ListaSimpleDistancias listaDistancias = new ListaSimpleDistancias();
            AR_ListaSimple visitados = new AR_ListaSimple();

            // 1. Inicializar distancias
            AR_Vertice temp = lista_primero;
            while (temp != null)
            {
                int distInicial;
                if (temp == Vorigen)
                {
                    distInicial = 0;
                }
                else
                {
                    distInicial = int.MaxValue;
                }

                listaDistancias.AgregarDistancias(temp, distInicial, null);
                temp = temp.sig;
            }

            // 2. Algoritmo principal
            while (visitados.cantidadVisitados < cantidadVertices)
            {
                // Obtener el nodo NO visitado con menor distancia
                ListaSimpleDistancias.NodoDistancia nodoMenor = ObtenerVisitadosConMenorDistancia(listaDistancias, visitados);

                // Si no hay más nodos accesibles → terminar
                if (nodoMenor == null || nodoMenor.Distancia == int.MaxValue)
                {
                    break;
                }

                AR_Vertice Vactual = nodoMenor.vertice;

                // Marcar como visitado
                visitados.AgregarVisitado(Vactual);

                // Si llegamos al destino termina
                if (Vactual == Vdestino)
                {
                    break;
                }

                // Evaluación de caminos más cortos
                AR_Arista tempArista = Vactual.lista_aristas;
                while (tempArista != null)
                {
                    // Nodo destino de la arista
                    AR_Vertice vDestinoArista = tempArista.destino;

                    // Si aún no está visitado
                    if (visitados.buscarVisitados(vDestinoArista) == false)
                    {
                        ListaSimpleDistancias.NodoDistancia nodoDestino = listaDistancias.obtenerNodo(vDestinoArista);

                        int nuevaDistancia = nodoMenor.Distancia + tempArista.distancia;


                        if (nuevaDistancia < nodoDestino.Distancia)
                        {
                            nodoDestino.Distancia = nuevaDistancia;
                            nodoDestino.Previo = Vactual; // actualizar previo
                        }
                    }

                    tempArista = tempArista.sig;
                }
            }

            // 3. Mostrar resultados
            Console.WriteLine("\n--- RESULTADO DEL DIJKSTRA ---");
            ListaSimpleDistancias.NodoDistancia nodoFinal = listaDistancias.obtenerNodo(Vdestino);

            if (nodoFinal.Distancia == int.MaxValue)
            {
                Console.WriteLine("No existe ruta desde " + Vorigen.dato + " hasta " + Vdestino.dato);
            }
            else
            {
                Console.WriteLine("Distancia mínima: " + nodoFinal.Distancia + "Km");
                Console.Write("Ruta óptima: ");
                MostrarRuta(listaDistancias, Vdestino);
                Console.WriteLine();
            }
        }

        public ListaSimpleDistancias.NodoDistancia ObtenerVisitadosConMenorDistancia(ListaSimpleDistancias listaDistancia, AR_ListaSimple Visitados)
        {
            ListaSimpleDistancias.NodoDistancia tem = listaDistancia.PrimerNodo;
            ListaSimpleDistancias.NodoDistancia menor = null;

            while (tem != null)
            {
                if (Visitados.buscarVisitados(tem.vertice) == false)
                {
                    // Si es el primero no visitado, o si tiene una distancia menor
                    if (menor == null || tem.Distancia < menor.Distancia)
                    {
                        menor = tem;
                    }
                }
                tem = tem.siguiente;
            }
            return menor;
        }

        //Motrar ruta con menor distancia
        public void MostrarRuta(ListaSimpleDistancias lista, AR_Vertice actual)
        {
            ListaSimpleDistancias.NodoDistancia nodo = lista.obtenerNodo(actual);

            if (nodo.Previo != null)
            {
                MostrarRuta(lista, nodo.Previo);

                // Buscar la distancia entre el previo y el actual
                AR_Arista aux = nodo.Previo.lista_aristas;
                while (aux != null)
                {
                    if (aux.destino == actual)
                    {
                        Console.Write(" -> (" + aux.distancia + ") -> ");
                        break;
                    }
                    aux = aux.sig;
                }
            }

            Console.Write(actual.dato);
        }

        //Mostrar distancia de cada vertice a sus adyacencias
        public void MostrarMatrizCostos()
        {
            AR_Vertice temp_i = lista_primero;
            while (temp_i != null)
            {
                if (temp_i.dato.Equals("Chota")) { Console.Write(temp_i.dato + "\t           -> "); }
                else if (temp_i.dato.Equals("Jaén")) { Console.Write(temp_i.dato + "\t           -> "); }
                else if (temp_i.dato.Equals("Cutervo")) { Console.Write(temp_i.dato + "\t           -> "); }
                else
                    Console.Write(temp_i.dato + "\t   -> ");
                AR_Arista temp_j = temp_i.lista_aristas;
                while (temp_j != null)
                {
                    Console.Write($"{temp_j.destino.dato} ({temp_j.distancia}Km)          ");
                    temp_j = temp_j.sig;
                }
                Console.WriteLine();
                temp_i = temp_i.sig;
            }
        }
    }
}
