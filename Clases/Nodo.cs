using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Nodo
    {
        public Cancion Dato;

        public Nodo siguiente;
        public Nodo anterior;

        public Nodo()
        {
            siguiente = null;
            anterior = this;
        }
    }
}
