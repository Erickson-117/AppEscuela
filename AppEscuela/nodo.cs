using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEscuela
{
    public sealed class nodo
    {
        //atributos del nodo
        public String Carnet { get; set; }

        public String Nombre { get; set; }

        public int Edad { get; set; }

        public nodo Next { get; set; }

        //metodo constructor
        public nodo(string carne, string nombre, int edad) 
        { 
            this.Carnet = carne;
            this.Nombre = nombre;
            this.Edad = edad;
            Next = null;
        }
    }
}
