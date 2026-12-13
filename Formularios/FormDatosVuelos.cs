using FlightLib;
using GestionUsuarios;
using System;
using System.Windows.Forms;

namespace Formularios
{
    // tabla con los datos de todos los vuelos y el contacto de su compañia
    public partial class FormDatosVuelos : Form
    {
        FlightPlanList lista;

        public FormDatosVuelos()
        {
            InitializeComponent();
        }

        // recibe la lista de vuelos del espacio aereo
        public void SetFlightPlans(FlightPlanList l)
        {
            lista = l;
        }

        // rellena la tabla, una fila por vuelo
        private void FormDatosVuelos_Load(object sender, EventArgs e)
        {
            tablaDatos.AllowUserToAddRows = false;
            tablaDatos.ReadOnly = true;
            tablaDatos.ColumnCount = 7;
            tablaDatos.RowCount = lista.GetNumber();

            tablaDatos.Columns[0].Name = "Vuelo";
            tablaDatos.Columns[1].Name = "Compañía";
            tablaDatos.Columns[2].Name = "Teléfono";
            tablaDatos.Columns[3].Name = "Email";
            tablaDatos.Columns[4].Name = "Posición actual (X, Y)";
            tablaDatos.Columns[5].Name = "Posición final (X, Y)";
            tablaDatos.Columns[6].Name = "Velocidad";

            // abrimos la base de datos una sola vez para todos los vuelos
            GestionCompanias gestion = new GestionCompanias();
            bool baseAbierta = false;
            if (gestion.Iniciar() == 0)
                baseAbierta = true;

            for (int i = 0; i < lista.GetNumber(); i++)
            {
                FlightPlan f = lista.GetFlightPlan(i);
                tablaDatos.Rows[i].Cells[0].Value = f.GetId();
                tablaDatos.Rows[i].Cells[1].Value = f.GetCompañia();

                Compania compania = null;
                if (baseAbierta == true)
                    compania = gestion.BuscarCompania(f.GetCompañia());

                if (compania == null)
                {
                    tablaDatos.Rows[i].Cells[2].Value = "No registrada";
                    tablaDatos.Rows[i].Cells[3].Value = "No registrada";
                }
                else
                {
                    tablaDatos.Rows[i].Cells[2].Value = compania.GetTelefono();
                    tablaDatos.Rows[i].Cells[3].Value = compania.GetEmail();
                }

                tablaDatos.Rows[i].Cells[4].Value = "(" + Math.Round(f.GetCurrentPosition().GetX(), 2) + ", " + Math.Round(f.GetCurrentPosition().GetY(), 2) + ")";
                tablaDatos.Rows[i].Cells[5].Value = "(" + Math.Round(f.GetFinalPosition().GetX(), 2) + ", " + Math.Round(f.GetFinalPosition().GetY(), 2) + ")";
                tablaDatos.Rows[i].Cells[6].Value = f.GetVelocidad();
            }

            if (baseAbierta == true)
                gestion.Cerrar();
        }

        // al clicar una fila se abre otra ventana con la distancia de ese vuelo a los demas
        private void tablaDatos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            // -1 si se ha clicado la cabecera
            if (index < 0)
                return;

            FlightPlan clickedFlightPlan = lista.GetFlightPlan(index);

            FormDistanciasVuelos formDistancias = new FormDistanciasVuelos();
            formDistancias.SetFlightPlans(clickedFlightPlan, lista);
            formDistancias.ShowDialog();
        }
    }
}