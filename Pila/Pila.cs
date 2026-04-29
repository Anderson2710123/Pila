using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pila
{
    internal class Pila
    {
        private Nodo top;
        private int size;

        public Pila()
        {
            top = null;
            size = 0;
        }
        public void Push(int valor)
        {
            Nodo nuevo = new Nodo(valor);

            if (top == null)
            {
                top = nuevo;
            }
            else
            {
                nuevo.anterior = top;
                top.siguiente = nuevo;
                top = nuevo;
            }

            size++;
        }
        public int Pop()
        {
            if (Empty())
            {
                Console.WriteLine("L pila está vacía");
                return -1;
            }

            int valor = top.valor;
            top = top.anterior;

            if (top != null)
            {
                top.siguiente = null;
            }

            size--;
            return valor;
        }
        public int Top()
        {
            if (Empty())
            {
                Console.WriteLine("La pila está vacía");
                return -1;
            }

            return top.valor;
        }
        public int Size()
        {
            return size;
        }
        public bool Empty()
        {
            return top == null;
        }
        public override string ToString()
        {
            Nodo aux = top;
            string texto = "";

            while (aux != null)
            {
                texto += aux.valor + " -> ";
                aux = aux.anterior;
            }

            return texto + "null";
        }
    }
}
