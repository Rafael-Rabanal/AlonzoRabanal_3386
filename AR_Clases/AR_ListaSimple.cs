using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AR_Clases
{
    public class AR_ListaSimple
    {
        public AR_Vertice PrimerVertice = null;
        public int cantidadVisitados = 0;
        public void AgregarVisitado(AR_Vertice v) //insertar Ls
        {
            AR_Vertice nuevoVertice = new AR_Vertice();
            nuevoVertice.dato = v.dato;
            nuevoVertice.lista_aristas = v.lista_aristas;
            if (PrimerVertice == null)
            {
                PrimerVertice = nuevoVertice;
            }
            else
            {
                AR_Vertice temp = PrimerVertice;
                while (temp.sig != null)
                {
                    temp = temp.sig;
                }
                temp.sig = nuevoVertice;
            }
            cantidadVisitados++;//visitando
        }
        public bool buscarVisitados(AR_Vertice v) //BuscarVisitados o Contiene
        {
            AR_Vertice temp = PrimerVertice;
            while (temp != null)
            {
                if (temp.dato == v.dato) //encontre, ya fue visitado!
                {
                    return true;
                }
                temp = temp.sig;
            }
            return false;
        }
        public class ListaSimpleDistancias
        {
            public class NodoDistancia
            {
                public AR_Vertice vertice;
                public int Distancia;
                public AR_Vertice Previo;
                public NodoDistancia siguiente = null;
            }

            public NodoDistancia PrimerNodo = null;
            public int cantidadnodos = 0;
            public void AgregarDistancias(AR_Vertice v, int Distancia, AR_Vertice previo) //insertar Ls
            {
                NodoDistancia nuevoNodo = new NodoDistancia();
                nuevoNodo.vertice = v;
                nuevoNodo.Distancia = Distancia;
                nuevoNodo.Previo = previo;
                if (PrimerNodo == null)
                {
                    PrimerNodo = nuevoNodo;
                }
                else
                {
                    NodoDistancia temp = PrimerNodo;
                    while (temp.siguiente != null)
                    {
                        temp = temp.siguiente;
                    }
                    temp.siguiente = nuevoNodo;
                }
                cantidadnodos++;
            }
            public NodoDistancia obtenerNodo(AR_Vertice v)
            {
                NodoDistancia temp = PrimerNodo;
                while (temp != null)
                {
                    if (temp.vertice == v) //Ya fue visitado!
                    {
                        return temp;
                    }
                    temp = temp.siguiente;
                }
                return null;
            }
        }
    }
}

