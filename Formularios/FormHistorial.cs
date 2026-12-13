using FlightLib;
using GestionUsuarios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Formularios
{
    // ventana con los cambios de velocidad hechos y el contacto de cada compañia
    public partial class FormHistorial : Form
    {
        List<CambioVelocidad> cambios;

        public FormHistorial()
        {
            InitializeComponent();
        }

        // recibe la lista de cambios de velocidad
        public void SetCambios(List<CambioVelocidad> c)
        {
            cambios = c;
        }

        // rellena la tabla, una fila por cambio
        private void FormHistorial_Load(object sender, EventArgs e)
        {
            tablaHistorial.AllowUserToAddRows = false;
            tablaHistorial.ReadOnly = true;
            tablaHistorial.ColumnCount = 7;
            tablaHistorial.RowCount = cambios.Count;

            tablaHistorial.Columns[0].Name = "Hora";
            tablaHistorial.Columns[1].Name = "Vuelo";
            tablaHistorial.Columns[2].Name = "Compañía";
            tablaHistorial.Columns[3].Name = "Velocidad anterior";
            tablaHistorial.Columns[4].Name = "Velocidad nueva";
            tablaHistorial.Columns[5].Name = "Teléfono";
            tablaHistorial.Columns[6].Name = "Email";

            if (cambios.Count == 0)
            {
                infoLabel.Text = "Todavía no se ha cambiado ninguna velocidad.";
                return;
            }

            // abrimos la base de datos una sola vez para todos los cambios
            GestionCompanias gestion = new GestionCompanias();
            bool baseAbierta = false;
            if (gestion.Iniciar() == 0)
                baseAbierta = true;

            for (int i = 0; i < cambios.Count; i++)
            {
                CambioVelocidad c = cambios[i];
                tablaHistorial.Rows[i].Cells[0].Value = c.GetFechaHora();
                tablaHistorial.Rows[i].Cells[1].Value = c.GetIdVuelo();
                tablaHistorial.Rows[i].Cells[2].Value = c.GetCompania();
                tablaHistorial.Rows[i].Cells[3].Value = Math.Round(c.GetVelocidadAnterior(), 2);
                tablaHistorial.Rows[i].Cells[4].Value = Math.Round(c.GetVelocidadNueva(), 2);

                Compania compania = null;
                if (baseAbierta == true)
                    compania = gestion.BuscarCompania(c.GetCompania());

                if (compania == null)
                {
                    tablaHistorial.Rows[i].Cells[5].Value = "No registrada";
                    tablaHistorial.Rows[i].Cells[6].Value = "No registrada";
                }
                else
                {
                    tablaHistorial.Rows[i].Cells[5].Value = compania.GetTelefono();
                    tablaHistorial.Rows[i].Cells[6].Value = compania.GetEmail();
                }
            }

            if (baseAbierta == true)
                gestion.Cerrar();
        }

        // guarda los cambios en un fichero de texto con el contacto de cada compañia
        private void guardarButton_Click(object sender, EventArgs e)
        {
            if (cambios.Count == 0)
            {
                MessageBox.Show("No hay cambios de velocidad para guardar.");
                return;
            }

            SaveFileDialog dialogo = new SaveFileDialog();
            dialogo.Filter = "Archivos de texto (*.txt)|*.txt";
            dialogo.Title = "Guardar los cambios de velocidad";
            dialogo.FileName = "cambios_velocidad.txt";

            if (dialogo.ShowDialog() != DialogResult.OK)
                return;

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se encuentra la base de datos (BaseDatos\\datos.db).");
                return;
            }

            try
            {
                gestion.GuardarInformeCambios(cambios, dialogo.FileName);
                MessageBox.Show("Cambios guardados en " + dialogo.FileName);
            }
            catch (Exception)
            {
                MessageBox.Show("No se ha podido guardar el fichero.");
            }
            gestion.Cerrar();
        }
    }
}