using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.IO;
using FlightLib;

namespace GestionUsuarios
{
    public class GestionCompanias
    {
        SQLiteConnection cnx;

        // abre la base de datos
        // devuelve 0 si va bien y -1 si no encuentra el fichero
        // también crea la tabla de compañías si no existe
        public int Iniciar()
        {
            string ruta = "..\\..\\..\\BaseDatos\\datos.db";

            if (File.Exists(ruta) == false)
                return -1;

            string dataSource = "Data Source=" + ruta;
            cnx = new SQLiteConnection(dataSource);
            cnx.Open();

            string query = "CREATE TABLE IF NOT EXISTS companias (nombre TEXT PRIMARY KEY, telefono INTEGER NOT NULL, email TEXT NOT NULL)";
            SQLiteCommand cmd = new SQLiteCommand(query, cnx);
            cmd.ExecuteNonQuery();
            return 0;
        }

        // cierra la base de datos
        public void Cerrar()
        {
            cnx.Close();
        }

        // comprueba si existe una compañía con el nombre dado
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

        // añade una compañía a la base de datos
        // devuelve 0 si se añade correctamente y -1 si ya existe una compañía con ese nombre
        public int AñadirCompania(string nombre, int telefono, string email)
        {
            if (ExisteCompania(nombre))
                return -1;
            string query = "INSERT INTO companias VALUES ('" + nombre + "', " + telefono + ", '" + email + "')";
            SQLiteCommand cmd = new SQLiteCommand(query, cnx);
            int rows = cmd.ExecuteNonQuery();

            if (rows == 1)
                return 0;
            else
                return -1;
        }

        // elimina una compañía de la base de datos, si se elimina devuelve true, si no devuelve false
        public bool EliminarCompania(string nombre)
        {
            string query = "DELETE FROM companias WHERE nombre='" + nombre + "'";
            SQLiteCommand cmd = new SQLiteCommand(query, cnx);
            int rows = cmd.ExecuteNonQuery();
            return rows > 0;
        }

        // devuelve una lista con todas las compañías en la base de datos
        public List<Compania> ListaCompanias()
        { 
            List<Compania> lista = new List<Compania>();

            DataTable dt = new DataTable();
            string sql = "SELECT * FROM companias";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);

            int i = 0;
            while (i < dt.Rows.Count)
            {
                string nombre = dt.Rows[i]["nombre"].ToString();
                int telefono = Convert.ToInt32(dt.Rows[i]["telefono"]);
                string email = dt.Rows[i]["email"].ToString();
                Compania c = new Compania(nombre, telefono, email);
                lista.Add(c);
                i++;
            }
            return lista;
        }

    }
}
