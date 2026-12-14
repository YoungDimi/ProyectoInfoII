using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.IO;
using FlightLib;
using System;

namespace GestionUsuarios
{
    // funciones de la tabla de compañias de la base de datos
    public class GestionCompanias
    {
        SQLiteConnection cnx;

        // abre la base de datos
        // devuelve 0 si va bien y -1 si no encuentra el fichero
        public int Iniciar()
        {
            string ruta = "..\\..\\..\\BaseDatos\\datos.db";

            if (File.Exists(ruta) == false)
                return -1;

            string dataSource = "Data Source=" + ruta;
            cnx = new SQLiteConnection(dataSource);
            cnx.Open();
            return 0;
        }

        // cierra la base de datos
        public void Cerrar()
        {
            cnx.Close();
        }

        // devuelve true si ya hay una compañia con ese nombre
        public bool ExisteCompania(string nombre)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias WHERE nombre='" + nombre + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        // devuelve la compañia con ese nombre, null si no esta en la base de datos
        public Compania BuscarCompania(string nombre)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias WHERE nombre='" + nombre + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);

            if (dt.Rows.Count == 0)
                return null;

            string telefono = dt.Rows[0]["telefono"].ToString();
            string email = dt.Rows[0]["email"].ToString();
            return new Compania(nombre, telefono, email);
        }

        // añade una compañia nueva
        // devuelve 0 si va bien y -1 si ya existe o no se ha podido añadir
        public int AñadirCompania(string nombre, string telefono, string email)
        {
            if (ExisteCompania(nombre) == true)
                return -1;

            string sql = "INSERT INTO companias VALUES ('" + nombre + "', '" + telefono + "', '" + email + "')";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            int filas = command.ExecuteNonQuery();

            if (filas == 1)
                return 0;
            else
                return -1;
        }

        // añade las compañias de la lista que no esten ya
        // devuelve cuantas se han añadido
        public int AñadirCompanias(List<Compania> companias)
        {
            int añadidas = 0;
            for (int i = 0; i < companias.Count; i++)
            {
                Compania c = companias[i];
                if (AñadirCompania(c.GetNombre(), c.GetTelefono(), c.GetEmail()) == 0)
                    añadidas++;
            }
            return añadidas;
        }

        // borra la compañia con ese nombre
        // devuelve true si se ha borrado y false si no existia
        public bool EliminarCompania(string nombre)
        {
            string sql = "DELETE FROM companias WHERE nombre='" + nombre + "'";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            int filas = command.ExecuteNonQuery();

            if (filas > 0)
                return true;
            else
                return false;
        }

        // devuelve una lista con todas las compañias ordenadas por nombre
        public List<Compania> ListaCompanias()
        {
            List<Compania> lista = new List<Compania>();

            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias ORDER BY nombre";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                string nombre = dt.Rows[i]["nombre"].ToString();
                string telefono = dt.Rows[i]["telefono"].ToString();
                string email = dt.Rows[i]["email"].ToString();
                lista.Add(new Compania(nombre, telefono, email));
            }
            return lista;
        }

        // borra todas las compañias de la tabla
        public void EliminarTodasLasCompanias()
        {
            string sql = "DELETE FROM companias";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            command.ExecuteNonQuery();
        }

        // escribe en un fichero cada cambio de velocidad con el telefono y email de su compañia
        // la base de datos tiene que estar abierta (Iniciar) antes de llamarlo
        public bool GuardarInformeCambios(List<CambioVelocidad> cambios, string ruta)
        {
            try
            {
                using (StreamWriter W = new StreamWriter(ruta))
                {
                    W.WriteLine("CAMBIOS DE VELOCIDAD PARA RESOLVER CONFLICTOS");
                    W.WriteLine("");

                    for (int i = 0; i < cambios.Count; i++)
                    {
                        CambioVelocidad c = cambios[i];
                        string telefono = "no registrada";
                        string email = "no registrada";
                        Compania compania = BuscarCompania(c.GetCompania());
                        if (compania != null)
                        {
                            telefono = compania.GetTelefono();
                            email = compania.GetEmail();
                        }

                        W.WriteLine("Vuelo " + c.GetIdVuelo() + " (" + c.GetCompania() + ")");
                        W.WriteLine("   Hora del cambio: " + c.GetFechaHora());
                        W.WriteLine("   Velocidad: " + Math.Round(c.GetVelocidadAnterior(), 2) + " -> " + Math.Round(c.GetVelocidadNueva(), 2));
                        W.WriteLine("   Contacto: teléfono " + telefono + ", email " + email);
                        W.WriteLine("");
                    }
                }
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
