using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROFEPRACTICA04092025
{
    internal class Clase
    {

        Nodo Primero = new Nodo();
        Nodo Ultimo = new Nodo();
        

        public Clase() {
            Primero = null;
            Ultimo = null;
        
        }

        public void insertar(int valor) {

            Nodo actualizar = new Nodo();
            actualizar.Numero= valor;
            if (Primero == null)
            {

                Primero = actualizar;
                actualizar.Siguiente = Primero;
                Ultimo = actualizar;
            }
            else {
                Ultimo.Siguiente = actualizar;
                actualizar.Siguiente = Primero;
                Ultimo = actualizar;
            }
        }
        public void mostrar(ListBox list) {

            if (Primero == null) {
                return;
            }

            Nodo actual = Primero;

            do
            {
                list.Items.Add(actual.Numero);
                actual = actual.Siguiente;
            } while (actual != Primero);
        
        }

        public void eliminar(int num)
        {
            if (Primero == null)
            {
                return;
            }
            Nodo Actual = Primero;


            Nodo Anterior = null;

            do
            {
                if (Actual.Numero == num) {

                    if (Actual == Primero)
                    {
                        Primero = Primero.Siguiente;
                        Ultimo.Siguiente = Primero;

                        if (Primero == Ultimo)
                        {
                            Primero = null;
                            Ultimo = null;
                        }
                    }
                    else if (Actual == Ultimo)
                    {
                        Ultimo = Anterior;
                        Ultimo.Siguiente = Primero;

                    }
                    else
                    {
                        Anterior.Siguiente = Actual.Siguiente;
                    }
                    return;
                }
                
                Anterior = Actual;
                Actual = Actual.Siguiente;



            } while (Actual != Primero);
        
        }
    }
}
