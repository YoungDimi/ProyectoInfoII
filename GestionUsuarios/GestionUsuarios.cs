using System.Data;
using System.Data.SQLite;
using System.IO;

namespace GestionUsuarios
{
    // funciones de la base de datos de usuarios
    public class GestionUsuarios
    {
        SQLiteConnection cnx;

        // busca la base de datos desde la carpeta de la aplicación hacia arriba
        internal static string ObtenerRutaBaseDatos()
        {
            DirectoryInfo directorio = new DirectoryInfo(System.AppDomain.CurrentDomain.BaseDirectory);
            while (directorio != null)
            {
                string ruta = Path.Combine(directorio.FullName, "BaseDatos", "datos.db");
                if (File.Exists(ruta))
                    return ruta;

                directorio = directorio.Parent;
            }

            return null;
        }

        // abre la base de datos
        // devuelve 0 si va bien y -1 si no encuentra el fichero
        public int Iniciar()
        {
            string ruta = ObtenerRutaBaseDatos();
            if (ruta == null)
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

        // devuelve true si el nombre y la contraseña son de un usuario registrado
        public bool Autenticar(string nombre, string password)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE nombre='" + nombre + "' AND password='" + password + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);

            if (dt.Rows.Count == 1)
                return true;
            else
                return false;
        }

        // devuelve true si ya hay un usuario con ese nombre
        public bool ExisteUsuario(string nombre)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM usuarios WHERE nombre='" + nombre + "'";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, cnx);
            adp.Fill(dt);

            if (dt.Rows.Count > 0)
                return true;
            else
                return false;
        }

        // añade un usuario nuevo
        // devuelve 0 si va bien y -1 si no
        public int Registrar(string nombre, string password)
        {
            string sql = "INSERT INTO usuarios VALUES ('" + nombre + "', '" + password + "')";
            SQLiteCommand command = new SQLiteCommand(sql, cnx);
            int filas = command.ExecuteNonQuery();

            if (filas == 1)
                return 0;
            else
                return -1;
        }

    }
}
