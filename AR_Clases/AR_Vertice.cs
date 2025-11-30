using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AR_Clases
{
    public class AR_Vertice
    {
        public string dato;//nombre ciudad
        public AR_Vertice sig = null;
        public AR_Arista lista_aristas = null;//primero

        public void InsertarArista(AR_Vertice destino, int costo)
        {
            //1. Crear espacio de memoria
            AR_Arista nuevo = new AR_Arista();
            nuevo.destino = destino;
            nuevo.distancia = costo;

            //caso 1: lista vacia
            if (lista_aristas == null)
            {
                lista_aristas = nuevo;
            }
            else
            {
                //caso 2: lista no esta vacia
                //ubicar al ultimo
                AR_Arista temp = lista_aristas;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                //temp=ultimo
                temp.sig = nuevo;
            }
        }
        //mostrar
        public void MostrarAristas()
        {
            AR_Arista temp = lista_aristas;
            int i = 1;
            while (temp != null)
            {
                Console.WriteLine("-> " + i + ". " + temp.destino.dato + "\t$" + temp.distancia);
                temp = temp.sig;
                i++;
            }
        }
    }
}
