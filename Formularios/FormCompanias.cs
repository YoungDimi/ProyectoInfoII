using GestionUsuarios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FlightLib;

namespace Formularios
{
    public partial class FormCompanias : Form
    {
        public FormCompanias()
        {
            InitializeComponent();
        }
        // al cargar la ventana se rellena la lista con las compañías de la base de datos
        private void FormCompanias_Load(object sender, EventArgs e)
        {
            ConfigurarGrid();
            RecargarLista();
        }

        // define las columnas del grid y propiedades de visualización
        // solo se ejecuta una vez al cargar la ventana
        private void ConfigurarGrid()
        {
            gridCompanias.AllowUserToAddRows = false;
            gridCompanias.ReadOnly = true;
            gridCompanias.ColumnCount = 3;
            gridCompanias.Columns[0].HeaderText = "Nombre";
            gridCompanias.Columns[1].HeaderText = "Teléfono";
            gridCompanias.Columns[2].HeaderText = "Email";
        }

        // lee la lista de compañías de la base de datos y la muestra en el grid
        private void RecargarLista()
        {
            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se ha encontrado la base de datos.", "Error");
                return;
            }
            List<Compania> companias = gestion.ListaCompanias();
            gestion.Cerrar();

            gridCompanias.Rows.Clear();
            for (int i = 0; i < companias.Count; i++)
            {
                gridCompanias.Rows.Add(companias[i].GetNombre(), 
                                       companias[i].GetTelefono(), 
                                       companias[i].GetEmail());
            }
        }

        // añade la compañía puesta en los campos de texto a la base de datos y recarga el grid
        private void añadirButton_Click(object sender, EventArgs e)
        {
            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se ha encontrado la base de datos.", "Error");
                return;
            }
            try
            {
                string nombre = nombreBox.Text;
                int telefono = Convert.ToInt32(telefonoBox.Text);
                string email = emailBox.Text;

                int resultado = gestion.AñadirCompania(nombre, telefono, email);
                if (resultado == -1)
                {
                    MessageBox.Show("Ya existe una compañía con ese nombre.", "Error");
                }
                else
                {
                    MessageBox.Show("Compañía añadida correctamente.", "Éxito");
                    RecargarLista();
                }

            }
            catch (FormatException)
            {
                MessageBox.Show("El teléfono debe ser un número entero.", "Error");
            }
            gestion.Cerrar();
        }
        // elimina la compañía seleccionada en el grid de la base de datos y recarga el grid
        private void quitarButton_Click(object sender, EventArgs e)
        {
            if (gridCompanias.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una compañía para eliminar.", "Error");
                return;
            }
            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se ha encontrado la base de datos.", "Error");
                return;
            }

            string nombre = gridCompanias.SelectedRows[0].Cells[0].Value.ToString();
            bool eliminada = gestion.EliminarCompania(nombre);
            gestion.Cerrar();
            
            if (eliminada)
            {
                MessageBox.Show("Compañía eliminada correctamente.", "Éxito");
                RecargarLista();
            }
            else
            {
                MessageBox.Show("No se ha podido eliminar la compañía.", "Error");
            }
        }
    }
}
