using FlightLib;
using GestionUsuarios;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;

namespace Formularios
{
    // ventana para ver, añadir y borrar las compañias de la base de datos
    public partial class FormCompanias : Form
    {
        public FormCompanias()
        {
            InitializeComponent();
        }

        // al abrir prepara las columnas de la tabla y la rellena
        private void FormCompanias_Load(object sender, EventArgs e)
        {
            gridCompanias.AllowUserToAddRows = false;
            gridCompanias.ReadOnly = true;
            gridCompanias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCompanias.MultiSelect = false;
            gridCompanias.ColumnCount = 3;
            gridCompanias.Columns[0].Name = "Nombre";
            gridCompanias.Columns[1].Name = "Teléfono";
            gridCompanias.Columns[2].Name = "Email";

            RecargarLista();
        }

        // lee las compañias de la base de datos y las pone en la tabla
        private void RecargarLista()
        {
            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se encuentra la base de datos (BaseDatos\\datos.db).");
                return;
            }
            List<Compania> companias = gestion.ListaCompanias();
            gestion.Cerrar();

            gridCompanias.RowCount = companias.Count;
            for (int i = 0; i < companias.Count; i++)
            {
                gridCompanias.Rows[i].Cells[0].Value = companias[i].GetNombre();
                gridCompanias.Rows[i].Cells[1].Value = companias[i].GetTelefono();
                gridCompanias.Rows[i].Cells[2].Value = companias[i].GetEmail();
            }
        }

        // devuelve true si el nombre no esta vacio y no lleva comillas ni punto y coma
        private bool NombreValido(string nombre)
        {
            if (nombre == "")
                return false;
            if (nombre.Contains("'") || nombre.Contains(";"))
                return false;
            return true;
        }

        // devuelve true si el telefono solo tiene cifras y espacios (y un + al principio)
        // y por lo menos 9 cifras
        private bool TelefonoValido(string telefono)
        {
            int cifras = 0;
            for (int i = 0; i < telefono.Length; i++)
            {
                char c = telefono[i];
                if (c >= '0' && c <= '9')
                    cifras++;
                else if (c != ' ' && !(c == '+' && i == 0))
                    return false;
            }

            if (cifras >= 9)
                return true;
            else
                return false;
        }

        // devuelve true si el email tiene @ y punto, y no lleva espacios, comillas ni punto y coma
        private bool EmailValido(string email)
        {
            if (email.Contains("@") == false || email.Contains(".") == false)
                return false;
            if (email.Contains(" ") || email.Contains("'") || email.Contains(";"))
                return false;
            return true;
        }

        // añade la compañia escrita en las casillas
        private void añadirButton_Click(object sender, EventArgs e)
        {
            string nombre = nombreBox.Text;
            string telefono = telefonoBox.Text;
            string email = emailBox.Text;

            if (NombreValido(nombre) == false)
            {
                MessageBox.Show("Escribe el nombre de la compañía (sin comillas ni punto y coma).");
                return;
            }
            if (TelefonoValido(telefono) == false)
            {
                MessageBox.Show("El teléfono tiene que tener al menos 9 cifras (puede llevar espacios y un + al principio).");
                return;
            }
            if (EmailValido(email) == false)
            {
                MessageBox.Show("Escribe un email válido, por ejemplo info@iberia.es");
                return;
            }

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se encuentra la base de datos (BaseDatos\\datos.db).");
                return;
            }
            int res = gestion.AñadirCompania(nombre, telefono, email);
            gestion.Cerrar();

            if (res == -1)
            {
                MessageBox.Show("Ya existe una compañía con ese nombre.");
                return;
            }

            MessageBox.Show("Compañía añadida.");
            nombreBox.Text = "";
            telefonoBox.Text = "";
            emailBox.Text = "";
            RecargarLista();
        }

        // lee un fichero con una compañia por linea (nombre;telefono;email) y las añade
        // si alguna linea esta mal no añade ninguna
        private void importarButton_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialogo = new OpenFileDialog();
            dialogo.Filter = "Archivos de texto (*.txt)|*.txt";
            dialogo.Title = "Selecciona el fichero de compañías (nombre;teléfono;email)";

            if (dialogo.ShowDialog() != DialogResult.OK)
                return;

            List<Compania> companias = new List<Compania>();
            try
            {
                StreamReader R = new StreamReader(dialogo.FileName);
                string linea = R.ReadLine();
                int numLinea = 1;
                while (linea != null)
                {
                    if (linea != "")
                    {
                        string[] trozos = linea.Split(';');
                        if (trozos.Length != 3 || NombreValido(trozos[0]) == false || TelefonoValido(trozos[1]) == false || EmailValido(trozos[2]) == false)
                        {
                            R.Close();
                            MessageBox.Show("Error en la línea " + numLinea + ". No se ha importado ninguna compañía.");
                            return;
                        }
                        companias.Add(new Compania(trozos[0], trozos[1], trozos[2]));
                    }
                    linea = R.ReadLine();
                    numLinea++;
                }
                R.Close();
            }
            catch (Exception)
            {
                MessageBox.Show("No se ha podido leer el fichero.");
                return;
            }

            if (companias.Count == 0)
            {
                MessageBox.Show("El fichero no tiene ninguna compañía.");
                return;
            }

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se encuentra la base de datos (BaseDatos\\datos.db).");
                return;
            }
            int añadidas = gestion.AñadirCompanias(companias);
            gestion.Cerrar();

            RecargarLista();
            MessageBox.Show("Se han añadido " + añadidas + " compañías. Las que ya existían no se han repetido.");
        }

        // borra la compañia seleccionada en la tabla, despues de preguntar
        private void quitarButton_Click(object sender, EventArgs e)
        {
            if (gridCompanias.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona en la tabla la compañía que quieres borrar.");
                return;
            }

            string nombre = gridCompanias.SelectedRows[0].Cells[0].Value.ToString();
            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres borrar " + nombre + "?", "Borrar compañía", MessageBoxButtons.YesNo);
            if (respuesta != DialogResult.Yes)
                return;

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se encuentra la base de datos (BaseDatos\\datos.db).");
                return;
            }
            bool borrada = gestion.EliminarCompania(nombre);
            gestion.Cerrar();

            if (borrada == true)
            {
                MessageBox.Show("Compañía borrada.");
                RecargarLista();
            }
            else
            {
                MessageBox.Show("No se ha podido borrar la compañía.");
            }
        }

        // borra todas las compañias, despues de preguntar
        private void quitarTodoButton_Click(object sender, EventArgs e)
        {
            if (gridCompanias.RowCount == 0)
            {
                MessageBox.Show("No hay compañías para borrar.");
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres borrar TODAS las compañías?", "Borrar todas", MessageBoxButtons.YesNo);
            if (respuesta != DialogResult.Yes)
                return;

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se encuentra la base de datos (BaseDatos\\datos.db).");
                return;
            }
            gestion.EliminarTodasLasCompanias();
            gestion.Cerrar();

            RecargarLista();
            MessageBox.Show("Se han borrado todas las compañías.");
        }
    }
}