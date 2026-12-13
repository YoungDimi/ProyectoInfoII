namespace FlightLib
{
    // compañia aerea con sus datos de contacto
    public class Compania
    {
        string nombre;
        string telefono;
        string email;

        // crea la compañia con su nombre, telefono y email
        public Compania(string nombre, string telefono, string email)
        {
            this.nombre = nombre;
            this.telefono = telefono;
            this.email = email;
        }

        // gets de cada dato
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