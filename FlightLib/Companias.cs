using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class Compania
    {
        string nombre;
        string telefono;
        string email;
        public Compania(string nombre, string telefono, string email)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
        }
        public string GetNombre()
        {
            return nombre;
        }
        public string GetTelefono()
        {
            return telefono;
        }
        public string GetEmail()
        {
            return email;
        }
    }
}
