using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pila
{
    internal class Nodo
    {
        public int valor;
        public Nodo siguiente;
        public Nodo anterior;

        public Nodo(int valor)
        {
            this.valor = valor;
            siguiente = null;
            anterior = null;
        }
    }
}
