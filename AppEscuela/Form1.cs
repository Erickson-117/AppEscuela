using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppEscuela
{
    public partial class Form1 : Form
    {

        ListaEnl lista = new ListaEnl();
        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGrid();
        }

        //configurar columnas del datagridview
        private void ConfigurarDataGrid()
        {
            dataGridViewLista.Columns.Clear();
            dataGridViewLista.Columns.Add("Carnet", "Carnet");
            dataGridViewLista.Columns.Add("Nombre", "Nombre");
            dataGridViewLista.Columns.Add("Edad", "Edad");
        }

        //metodo para validar los campos
        private bool ValidarCampos()
        {
            if (txtCarnet.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese carnet");
                return false;
            }

            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese nombre");
                return false;
            }

            if (!int.TryParse(txtEdad.Text, out int edad))
            {
                MessageBox.Show("Edad inválida");
                return false;
            }

            if (edad <= 0)
            {
                MessageBox.Show("Edad debe ser mayor a 0");
                return false;
            }

            if (lista.existeCarnet(txtCarnet.Text))
            {
                MessageBox.Show("El carnet ya existe");
                return false;
            }

            return true;
        }

        //metodo para actualizar datos enel datagrid
        private void ActualizarDataGrid()
        {
            dataGridViewLista.Rows.Clear();

            nodo actual = lista.obtenerCabeza();

            while (actual != null)
            {
                dataGridViewLista.Rows.Add(actual.Carnet, actual.Nombre, actual.Edad);
                actual = actual.Next;
            }
        }

        //boton para insertar al inicio
        private void btnInicio_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            lista.InsertarAlInicio(
                txtCarnet.Text,
                txtNombre.Text,
                int.Parse(txtEdad.Text)
            );

            ActualizarDataGrid();
        }

        //boton para insertar al final
        private void btnFinal_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            lista.insertarAlFinal(
                txtCarnet.Text,
                txtNombre.Text,
                int.Parse(txtEdad.Text)
            );

            ActualizarDataGrid();
        }

        //boton para insertar al medio
        private void btnMedio_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            if (!int.TryParse(txtPosicion.Text, out int posicion))
            {
                MessageBox.Show("Posición inválida");
                return;
            }

            if (!lista.InsertarAlMedio(
                txtCarnet.Text,
                txtNombre.Text,
                int.Parse(txtEdad.Text),
                posicion))
            {
                MessageBox.Show("Posición invalida");
            }

            ActualizarDataGrid();
        }

        //boton para eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese un numero de carnet");
                return;
            }

            if (!lista.eliminar(txtBuscar.Text))
            {
                MessageBox.Show("Registro no encontrado");
            }

            ActualizarDataGrid();
        }

        //boton para buscar
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if (txtBuscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese un numero de carnet");
                return;
            }

            nodo encontrado = lista.buscar(txtBuscar.Text);

            if (encontrado == null)
            {
                MessageBox.Show("Registro no encontrado");
            }
            else
            {
                MessageBox.Show(
                    "Carnet: " + encontrado.Carnet +
                    "\nNombre: " + encontrado.Nombre +
                    "\nEdad: " + encontrado.Edad
                );
            }
        }

    }
}
