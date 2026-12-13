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
            string ruta = GestionUsuarios.ObtenerRutaBaseDatos();
            if (ruta == null)
                return -1;

            string dataSource = "Data Source=" + ruta;
            cnx = new SQLiteConnection(dataSource);
            cnx.Open();

            string query = "CREATE TABLE IF NOT EXISTS companias (nombre TEXT PRIMARY KEY, telefono TEXT NOT NULL, email TEXT NOT NULL)";
            using (SQLiteCommand cmd = new SQLiteCommand(query, cnx))
                cmd.ExecuteNonQuery();

            MigrarTelefonoATexto();
            return 0;
        }

        private void MigrarTelefonoATexto()
        {
            string tipoTelefono = null;
            using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA table_info(companias)", cnx))
            using (SQLiteDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (string.Equals(reader["name"].ToString(), "telefono", StringComparison.OrdinalIgnoreCase))
                    {
                        tipoTelefono = reader["type"].ToString();
                        break;
                    }
                }
            }

            if (string.Equals(tipoTelefono, "TEXT", StringComparison.OrdinalIgnoreCase))
                return;

            using (SQLiteTransaction transaccion = cnx.BeginTransaction())
            {
                EjecutarComando("ALTER TABLE companias RENAME TO companias_legacy", transaccion);
                EjecutarComando(
                    "CREATE TABLE companias (nombre TEXT PRIMARY KEY, telefono TEXT NOT NULL, email TEXT NOT NULL)",
                    transaccion);
                EjecutarComando(
                    "INSERT INTO companias (nombre, telefono, email) SELECT nombre, CAST(telefono AS TEXT), email FROM companias_legacy",
                    transaccion);
                EjecutarComando("DROP TABLE companias_legacy", transaccion);
                transaccion.Commit();
            }
        }

        private void EjecutarComando(string sql, SQLiteTransaction transaccion)
        {
            using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx, transaccion))
                cmd.ExecuteNonQuery();
        }

        // cierra la base de datos
        public void Cerrar()
        {
            cnx.Close();
        }

        // comprueba si existe una compañía con el nombre dado
        public bool ExisteCompania(string nombre)
        {
            const string sql = "SELECT COUNT(*) FROM companias WHERE nombre = @nombre COLLATE NOCASE";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // busca una compañía por su nombre; devuelve null si no está registrada
        public Compania BuscarCompania(string nombre)
        {
            const string sql = "SELECT nombre, telefono, email FROM companias WHERE nombre = @nombre COLLATE NOCASE";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    return new Compania(
                        reader["nombre"].ToString(),
                        reader["telefono"].ToString(),
                        reader["email"].ToString());
                }
            }
        }

        // añade una compañía a la base de datos
        // devuelve 0 si se añade correctamente y -1 si ya existe una compañía con ese nombre
        public int AñadirCompania(string nombre, string telefono, string email)
        {
            if (ExisteCompania(nombre))
                return -1;

            const string sql = "INSERT INTO companias (nombre, telefono, email) VALUES (@nombre, @telefono, @email)";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@telefono", telefono);
                cmd.Parameters.AddWithValue("@email", email);
                return cmd.ExecuteNonQuery() == 1 ? 0 : -1;
            }
        }

        // importa compañías en una transacción e ignora las que ya están registradas
        public int AñadirCompanias(List<Compania> companias)
        {
            int añadidas = 0;
            using (SQLiteTransaction transaccion = cnx.BeginTransaction())
            {
                const string sql = "INSERT INTO companias (nombre, telefono, email) " +
                    "SELECT @nombre, @telefono, @email " +
                    "WHERE NOT EXISTS (SELECT 1 FROM companias WHERE nombre = @nombre COLLATE NOCASE)";

                for (int i = 0; i < companias.Count; i++)
                {
                    using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx, transaccion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", companias[i].GetNombre());
                        cmd.Parameters.AddWithValue("@telefono", companias[i].GetTelefono());
                        cmd.Parameters.AddWithValue("@email", companias[i].GetEmail());
                        añadidas += cmd.ExecuteNonQuery();
                    }
                }

                transaccion.Commit();
            }

            return añadidas;
        }

        // elimina una compañía de la base de datos, si se elimina devuelve true, si no devuelve false
        public bool EliminarCompania(string nombre)
        {
            const string sql = "DELETE FROM companias WHERE nombre = @nombre COLLATE NOCASE";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        // devuelve una lista con todas las compañías en la base de datos
        public List<Compania> ListaCompanias()
        { 
            List<Compania> lista = new List<Compania>();

            DataTable dt = new DataTable();
            string sql = "SELECT nombre, telefono, email FROM companias ORDER BY nombre COLLATE NOCASE";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);

            int i = 0;
            while (i < dt.Rows.Count)
            {
                string nombre = dt.Rows[i]["nombre"].ToString();
                string telefono = dt.Rows[i]["telefono"].ToString();
                string email = dt.Rows[i]["email"].ToString();
                Compania c = new Compania(nombre, telefono, email);
                lista.Add(c);
                i++;
            }
            return lista;
        }
        public void EliminarTodasLasCompanias()
        {
            const string sql = "DELETE FROM companias";
            using (SQLiteCommand cmd = new SQLiteCommand(sql, cnx))
            {
                cmd.ExecuteNonQuery();
            }
        }

    }
}
