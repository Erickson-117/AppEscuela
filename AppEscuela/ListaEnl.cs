using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Threading.Tasks;

namespace AppEscuela
{
    public class ListaEnl
    {
        //atributos de la lista

        public nodo cabeza { get; set; }
        public nodo final { get; set; }

        public int count { get; set; }

        public int Count => count;
        public bool IsEmpty => count == 0;

        //metodo insertar al inicio
        public void InsertarAlInicio(string carnet, string nombre, int edad)
        {
            nodo nuevoNodo = new nodo(carnet, nombre, edad);

            nuevoNodo.Next = cabeza;
            cabeza= nuevoNodo;

            if (final == null)
                final = cabeza;

            count++;
        }

        //metodo insertar al final
        public void insertarAlFinal(string carnet, string nombre, int edad)
        {
            nodo nuevoNodo = new nodo(carnet, nombre, edad);

            if (cabeza == null)
            {
                cabeza = nuevoNodo;
                final = nuevoNodo;
            }
            else
            {
                final.Next = nuevoNodo;
                final = nuevoNodo;
            }

            count++;
        }

        //metodo para insertar al medio
        public bool InsertarAlMedio(string carnet, string nombre, int edad, int posicion)
        {
            if (posicion < 1 || posicion > count + 1)
                return false;

            if (posicion == 1)
            {
                InsertarAlInicio(carnet, nombre, edad);
                return true;
            }

            nodo nuevoNodo = new nodo(carnet, nombre, edad);
            nodo actual = cabeza;

            for (int i = 1; i < posicion -1; i++)
            {
                actual = actual.Next;
            }

            nuevoNodo.Next = actual.Next;
            actual.Next= nuevoNodo;

            if (nuevoNodo.Next == null)
                final = nuevoNodo;

            count++;
            
            return true;
        }

        //metodo para eliminar
        public bool eliminar(string carnet)
        {
            if (cabeza == null)
                return false;

            if (cabeza.Carnet.Equals(carnet, StringComparison.OrdinalIgnoreCase))
            {
                cabeza = cabeza.Next;
                count--;
                return true;
            }

            nodo Actual = cabeza;

            while(Actual.Next != null && !Actual.Next.Nombre.Equals(StringComparison.OrdinalIgnoreCase))
            {
                Actual = Actual.Next;
            }

            if (Actual.Next != null)
                return false;

            Actual.Next = Actual.Next.Next;

            if (Actual.Next == null)
                final = Actual;

            count--;
            return true;
            
        }

        //metodo para buscar
        public nodo buscar(string carnet)
        {
            nodo Actual = cabeza;

            while (Actual != null)
            {
                if (Actual.Carnet.Equals(carnet, StringComparison.OrdinalIgnoreCase))
                return Actual;

                Actual = Actual.Next;
            }

            return null;
        }

        //metodo para recorrer lista
        public nodo obtenerCabeza()
        {
            return cabeza;
        }

        //metodo para validar carnet
        public bool existeCarnet(string carnet)
        {
            nodo actual = cabeza;

            while (actual != null)
            {
                if (actual.Carnet.Equals(carnet, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                actual = actual.Next;
            }

            return false;
        }
    }
}
