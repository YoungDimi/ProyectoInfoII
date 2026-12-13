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

        // pone en las casillas los datos del vuelo y el contacto de su compañía
        private void FlightInfo_Load(object sender, EventArgs e)
        {
            Xbox.Text = Convert.ToString(myflight.GetCurrentPosition().GetX());
            Ybox.Text = Convert.ToString(myflight.GetCurrentPosition().GetY());
            Speedbox.Text = Convert.ToString(myflight.GetVelocidad());
            compañiaBox.Text = myflight.GetCompañia();

            GestionCompanias gestion = new GestionCompanias();
            if (gestion.Iniciar() == -1)
            {
                telefonoBox.Text = "No registrada";
                emailBox.Text = "No registrada";
                return;
            }

            try
            {
                Compania compania = gestion.BuscarCompania(myflight.GetCompañia());
                if (compania == null)
                {
                    telefonoBox.Text = "No registrada";
                    emailBox.Text = "No registrada";
                }
                else
                {
                    telefonoBox.Text = Convert.ToString(compania.GetTelefono());
                    emailBox.Text = compania.GetEmail();
                }
            }
            finally
            {
                gestion.Cerrar();
            }
        }

        // cierra la ventana
        private void button1_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }
    }
}
