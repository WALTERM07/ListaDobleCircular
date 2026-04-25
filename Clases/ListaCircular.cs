using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class ListaCircular
    {
        public Nodo primero;
        public void IngresarFinal(Cancion c)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = c;
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo ultimo = primero.anterior;
                ultimo.siguiente = nuevo;
                nuevo.anterior = ultimo;
                nuevo.siguiente = primero;
                primero.anterior = nuevo;
            }
        }
        public void IngresarInicio(Cancion d)
        {
            Nodo nuevo = new Nodo();
            nuevo.Dato = d;
            if (primero == null)
            {
                primero = nuevo;
            }
            else
            {
                Nodo ultimo = primero.anterior;
                ultimo.siguiente = nuevo;
                nuevo.anterior = ultimo;
                nuevo.siguiente = primero;
                primero.anterior = nuevo;
                primero = nuevo;
            }
        }
        public void Mostrar()
        {
            Nodo temp = primero;
            do
            {
                Console.WriteLine(temp.Dato);
                temp = temp.siguiente;
            } while (temp != primero);

        }
        public void BuscarArtista(string artista)
        {
            Nodo temp = primero;

            do
            {
                if (temp.Dato.Artista == artista)
                {
                    Console.WriteLine($"Dato encontrado : {temp.Dato}");
                }
                temp = temp.siguiente;

            } while (temp != primero);
        }
    }
}
