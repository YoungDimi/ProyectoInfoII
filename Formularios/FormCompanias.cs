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
using System.Net.Mail;
using System.IO;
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
            gridCompanias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridCompanias.MultiSelect = false;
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

            List<Compania> companias;
            try
            {
                companias = gestion.ListaCompanias();
            }
            finally
            {
                gestion.Cerrar();
            }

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
            string nombre = nombreBox.Text.Trim();
            string telefono = telefonoBox.Text.Trim();
            string email = emailBox.Text.Trim();

            if (!NombreValido(nombre))
            {
                MessageBox.Show("Introduce un nombre de compañía válido (letras, números y separadores habituales).", "Error");
                nombreBox.Focus();
                return;
            }

            if (!TelefonoValido(telefono))
            {
                MessageBox.Show("Introduce un teléfono válido: de 7 a 15 cifras, con prefijo internacional opcional.", "Error");
                telefonoBox.Focus();
                return;
            }

            if (!EmailValido(email))
            {
                MessageBox.Show("Introduce una dirección de email válida.", "Error");
                emailBox.Focus();
                return;
            }

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se ha encontrado la base de datos.", "Error");
                return;
            }

            int resultado;
            try
            {
                resultado = gestion.AñadirCompania(nombre, telefono, email);
            }
            finally
            {
                gestion.Cerrar();
            }

            if (resultado == -1)
            {
                MessageBox.Show("Ya existe una compañía con ese nombre.", "Error");
                return;
            }

            MessageBox.Show("Compañía añadida correctamente.", "Éxito");
            nombreBox.Clear();
            telefonoBox.Clear();
            emailBox.Clear();
            RecargarLista();
        }
        private bool NombreValido(string nombre)
        {
            if (nombre.Length == 0 || nombre.Length > 100)
                return false;

            bool contieneLetra = false;
            for (int i = 0; i < nombre.Length; i++)
            {
                char caracter = nombre[i];
                if (char.IsLetter(caracter))
                {
                    contieneLetra = true;
                    continue;
                }

                if (char.IsDigit(caracter) || caracter == '.' || caracter == ',' ||
                    caracter == '&' || caracter == '\'' || caracter == '’' ||
                    caracter == '-' || caracter == '(' || caracter == ')' ||
                    (caracter == ' ' && i > 0 && nombre[i - 1] != ' '))
                    continue;

                return false;
            }

            return contieneLetra;
        }

        private bool TelefonoValido(string telefono)
        {
            if (telefono.Length == 0 || telefono.Length > 25)
                return false;

            int cifras = 0;
            bool parentesisAbierto = false;
            bool parentesisUsado = false;
            if (!char.IsDigit(telefono[0]) && telefono[0] != '+')
                return false;

            if (!char.IsDigit(telefono[telefono.Length - 1]))
                return false;

            for (int i = 0; i < telefono.Length; i++)
            {
                char caracter = telefono[i];
                if (caracter >= '0' && caracter <= '9')
                {
                    cifras++;
                    continue;
                }

                if (caracter == '+' && i == 0)
                    continue;

                if (caracter == '(' && !parentesisAbierto && !parentesisUsado)
                {
                    parentesisAbierto = true;
                    parentesisUsado = true;
                    continue;
                }

                if (caracter == ')' && parentesisAbierto)
                {
                    parentesisAbierto = false;
                    continue;
                }

                if (caracter == ' ' || caracter == '-' || caracter == '.')
                    continue;

                return false;
            }

            return !parentesisAbierto && cifras >= 7 && cifras <= 15;
        }

        private bool EmailValido(string email)
        {
            if (email.Length == 0 || email.Length > 254)
                return false;

            try
            {
                MailAddress direccion = new MailAddress(email);
                return direccion.Address == email && email.IndexOf(' ') < 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private void importarButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Filter = "Archivos de compañías (*.txt;*.csv)|*.txt;*.csv|Todos los archivos (*.*)|*.*";
                dialogo.Title = "Selecciona el fichero de compañías";
                if (dialogo.ShowDialog(this) != DialogResult.OK)
                    return;

                string[] lineas;
                try
                {
                    lineas = File.ReadAllLines(dialogo.FileName);
                }
                catch (IOException ex)
                {
                    MessageBox.Show("No se pudo leer el fichero: " + ex.Message, "Error");
                    return;
                }
                catch (UnauthorizedAccessException ex)
                {
                    MessageBox.Show("No se pudo acceder al fichero: " + ex.Message, "Error");
                    return;
                }

                List<Compania> companias = new List<Compania>();
                HashSet<string> nombres = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                bool primeraLineaConDatos = true;

                for (int i = 0; i < lineas.Length; i++)
                {
                    string linea = lineas[i].Trim();
                    if (linea.Length == 0)
                        continue;

                    string[] campos = linea.Split(';');
                    if (primeraLineaConDatos && EsCabeceraCompanias(campos))
                    {
                        primeraLineaConDatos = false;
                        continue;
                    }
                    primeraLineaConDatos = false;

                    if (campos.Length != 3)
                    {
                        MessageBox.Show("Línea " + (i + 1) + ": se esperaban tres campos separados por punto y coma (nombre;teléfono;email). No se importó ningún dato.", "Fichero no válido");
                        return;
                    }

                    string nombre = campos[0].Trim();
                    string telefono = campos[1].Trim();
                    string email = campos[2].Trim();
                    if (!NombreValido(nombre) || !TelefonoValido(telefono) || !EmailValido(email))
                    {
                        MessageBox.Show("Línea " + (i + 1) + ": el nombre, teléfono o email no tiene un formato válido. No se importó ningún dato.", "Fichero no válido");
                        return;
                    }

                    if (!nombres.Add(nombre))
                    {
                        MessageBox.Show("Línea " + (i + 1) + ": el nombre de compañía aparece más de una vez. No se importó ningún dato.", "Fichero no válido");
                        return;
                    }

                    companias.Add(new Compania(nombre, telefono, email));
                }

                if (companias.Count == 0)
                {
                    MessageBox.Show("El fichero no contiene compañías para importar.", "Sin datos");
                    return;
                }

                GestionCompanias gestion = new GestionCompanias();
                if (gestion.Iniciar() == -1)
                {
                    MessageBox.Show("No se ha encontrado la base de datos.", "Error");
                    return;
                }

                int añadidas;
                try
                {
                    añadidas = gestion.AñadirCompanias(companias);
                }
                finally
                {
                    gestion.Cerrar();
                }

                RecargarLista();
                MessageBox.Show(
                    "Importación completada. Compañías añadidas: " + añadidas + ". Ya registradas y omitidas: " + (companias.Count - añadidas) + ".",
                    "Importación completada");
            }
        }

        private bool EsCabeceraCompanias(string[] campos)
        {
            return campos.Length == 3 &&
                string.Equals(campos[0].Trim(), "nombre", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(campos[1].Trim(), "telefono", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(campos[2].Trim(), "email", StringComparison.OrdinalIgnoreCase);
        }

        // elimina la compañía seleccionada en el grid de la base de datos y recarga el grid
        private void quitarButton_Click(object sender, EventArgs e)
        {
            if (gridCompanias.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una compañía para eliminar.", "Error");
                return;
            }

            DialogResult confirmacion = MessageBox.Show(
                "¿Quieres eliminar la compañía seleccionada?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (confirmacion != DialogResult.Yes)
                return;

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se ha encontrado la base de datos.", "Error");
                return;
            }

            string nombre = gridCompanias.SelectedRows[0].Cells[0].Value.ToString();
            bool eliminada;
            try
            {
                eliminada = gestion.EliminarCompania(nombre);
            }
            finally
            {
                gestion.Cerrar();
            }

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

        private void quitarTodoButton_Click(object sender, EventArgs e)
        {
            if (gridCompanias.Rows.Count == 0)
            {
                MessageBox.Show("No hay compañías para eliminar.", "Error");
                return;
            }

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                MessageBox.Show("No se ha encontrado la base de datos.", "Error");
                return;
            }

            try
            {
                gestion.EliminarTodasLasCompanias();
                MessageBox.Show("Todas las compañías eliminadas.", "Éxito");
            }
            finally
            {
                gestion.Cerrar();
            }

            RecargarLista();
        }
    }
}
