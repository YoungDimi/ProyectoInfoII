using FlightLib;
using GestionUsuarios;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace Formularios
{
    // tabla con los datos de todos los vuelos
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
            tablaDatos.Columns[0].Name = "Vuelo";
            tablaDatos.Columns[1].Name = "Compañía";
            tablaDatos.Columns[2].Name = "Teléfono";
            tablaDatos.Columns[3].Name = "Email";
            tablaDatos.Columns[4].Name = "Posición actual (X, Y)";
            tablaDatos.Columns[5].Name = "Posición final (X, Y)";
            tablaDatos.Columns[6].Name = "Velocidad";

            Dictionary<string, Compania> companias = new Dictionary<string, Compania>(StringComparer.OrdinalIgnoreCase);
            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == 0)
            {
                try
                {
                    List<Compania> registradas = gestion.ListaCompanias();
                    for (int i = 0; i < registradas.Count; i++)
                        companias[registradas[i].GetNombre()] = registradas[i];
                }
                finally
                {
                    gestion.Cerrar();
                }
            }

            tablaDatos.Rows.Clear();
            for (int i = 0; i < lista.GetNumber(); i++)
            {
                FlightPlan f = lista.GetFlightPlan(i);
                string telefono = "No registrada";
                string email = "No registrada";
                Compania compania;
                if (companias.TryGetValue(f.GetCompañia(), out compania))
                {
                    telefono = compania.GetTelefono();
                    email = compania.GetEmail();
                }

                tablaDatos.Rows.Add(
                    f.GetId(),
                    f.GetCompañia(),
                    telefono,
                    email,
                    "(" + Math.Round(f.GetCurrentPosition().GetX(), 3) + ", " + Math.Round(f.GetCurrentPosition().GetY(), 3) + ")",
                    "(" + Math.Round(f.GetFinalPosition().GetX(), 3) + ", " + Math.Round(f.GetFinalPosition().GetY(), 3) + ")",
                    f.GetVelocidad());
            }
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
