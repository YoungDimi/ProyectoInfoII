using FlightLib;
using System;
using System.Windows.Forms;

namespace Formularios
{
    // ventana para escribir los datos de un vuelo nuevo
    public partial class FormAddFlight : Form
    {
        FlightPlan nuevo = null; // se queda en null si se cierra sin crear el vuelo

        public FormAddFlight()
        {
            InitializeComponent();
        }

        // devuelve el vuelo creado, null si no se ha creado
        public FlightPlan GetFlightPlan()
        {
            return nuevo;
        }

        // comprueba los datos, crea el vuelo y cierra la ventana
        private void aceptarButton_Click(object sender, EventArgs e)
        {
            string id = idBox.Text;
            string compania = companiaBox.Text;

            if (id == "" || compania == "")
            {
                MessageBox.Show("Escribe el identificador y la compañía.");
                return;
            }

            // con espacios el fichero guardado no se podria volver a cargar
            if (id.Contains(" ") || compania.Contains(" "))
            {
                MessageBox.Show("El identificador y la compañía no pueden tener espacios.");
                return;
            }

            try
            {
                double velocidad = Convert.ToDouble(velocidadBox.Text);
                double ix = Convert.ToDouble(ixBox.Text);
                double iy = Convert.ToDouble(iyBox.Text);
                double fx = Convert.ToDouble(fxBox.Text);
                double fy = Convert.ToDouble(fyBox.Text);

                if (velocidad <= 0)
                {
                    MessageBox.Show("La velocidad tiene que ser mayor que 0.");
                    return;
                }
                if (ix == fx && iy == fy)
                {
                    MessageBox.Show("El punto inicial y el final no pueden ser el mismo.");
                    return;
                }

                nuevo = new FlightPlan(id, compania, ix, iy, fx, fy, velocidad);
                Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("La velocidad y las coordenadas tienen que ser números.");
            }
        }
    }
}