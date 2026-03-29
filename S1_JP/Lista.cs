using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace S1_JP
{
    internal class Lista
    {
        private Nodo primero;

        public Lista()
        {
            primero = null;
        }
        public void InsertarAlFinal(int valor)
        {
            Nodo nuevoNodo = new Nodo(valor);

            if (primero == null)
            {
                primero = nuevoNodo;
            }
            else
            {
                Nodo actual = primero;
                while (actual.Siguiente != null)
                {
                    actual = actual.Siguiente;
                }
                actual.Siguiente = nuevoNodo;
            }
        }
        public void Eliminar(int valor)
        {
            if (primero == null)
            {
                MessageBox.Show("Lista vacia, nada que eliminar!");
                return;
            }

            if (primero.Valor == valor)
            {
                primero = primero.Siguiente;
                return;
            }

            Nodo actual = primero;

            while (actual.Siguiente != null && actual.Siguiente.Valor != valor)
            {
                actual = actual.Siguiente;
            }

            if (actual.Siguiente == null)
            {
                MessageBox.Show($"El valor {valor} no se encontro en la lista");
            }
            else
            {
                actual.Siguiente = actual.Siguiente.Siguiente;
            }
        }
        public void ActualizarListBox(ListBox lisBox1)
        {
            lisBox1.Items.Clear();
            Nodo actual = primero;
            while (actual != null)
            {
                lisBox1.Items.Add(actual.Valor);
                actual = actual.Siguiente;
            }
        }
    }
}
