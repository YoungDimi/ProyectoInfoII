using FlightLib;
using GestionUsuarios;
using System;
using System.Windows.Forms;

namespace Formularios
{
    // ventana con los datos del avion en el que se ha hecho clic
    public partial class FlightInfo : Form
    {
        FlightPlan myflight;

        // recibe el vuelo que hay que mostrar
        public void SetFlightPlan(FlightPlan f)
        {
            this.myflight = f;
        }

        public FlightInfo()
        {
            InitializeComponent();
        }

        // pone en las casillas los datos del vuelo y el telefono y email de su compañia
        private void FlightInfo_Load(object sender, EventArgs e)
        {
            Xbox.Text = Convert.ToString(Math.Round(myflight.GetCurrentPosition().GetX(), 2));
            Ybox.Text = Convert.ToString(Math.Round(myflight.GetCurrentPosition().GetY(), 2));
            Speedbox.Text = Convert.ToString(myflight.GetVelocidad());
            compañiaBox.Text = myflight.GetCompañia();

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                telefonoBox.Text = "Sin base de datos";
                emailBox.Text = "Sin base de datos";
                return;
            }
            Compania compania = gestion.BuscarCompania(myflight.GetCompañia());
            gestion.Cerrar();

            if (compania == null)
            {
                telefonoBox.Text = "No registrada";
                emailBox.Text = "No registrada";
            }
            else
            {
                telefonoBox.Text = compania.GetTelefono();
                emailBox.Text = compania.GetEmail();
            }
        }

        // cierra la ventana
        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}