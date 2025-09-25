using System.Data.SqlClient;

namespace Ado_net_1
{
    public class RepositorioAlumnos
    {
        private List<Alumnos> listaAlumnos;
        private string cadena = "Data Source=OMEN\\SQLEXPRESS;Initial Catalog=CrudWindowsForm;Integrated Security=True;Persist Security Info=False;Pooling=False;Encrypt=False";

        public RepositorioAlumnos()
        {
            listaAlumnos = new List<Alumnos>();
        }

        public List<Alumnos> Listar()
        {
            listaAlumnos.Clear(); // Evita duplicados en cada consulta
            using (SqlConnection conn = new SqlConnection(cadena))
            {
                conn.Open();
                string sql = "SELECT Id,Nombre,Nota FROM Alumnos";
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        listaAlumnos.Add(new Alumnos
                        {
                            Id = reader.GetInt32(0),
                            Nombre = reader.GetString(1),
                            Nota = reader.GetInt32(2)
                        });
                    }
                }
            }
            return listaAlumnos;

        } //Ignorar por que existe en otro proyecto;

        public void Agregar(Alumnos a)
        {
            string query = "INSERT INTO Alumnos(Nombre, Nota) values (@nombre, @nota)";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@nombre", a.Nombre);
                comando.Parameters.AddWithValue("@nota", a.Nota);

                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    conexion.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al agregar el alumno: " + ex.Message);
                }
                catch
                {
                    throw new Exception("Error inesperado");
                }
            }
        }

        public void Eliminar(int id)
        {
            string query = "DELETE FROM Alumnos WHERE id=@id";
            using (SqlConnection conexion = new SqlConnection(cadena))
            {
                SqlCommand comando = new SqlCommand(query, conexion);
                comando.Parameters.AddWithValue("@id", id);
                try
                {
                    conexion.Open();
                    comando.ExecuteNonQuery();
                    conexion.Close();
                }
                catch (Exception ex)
                {
                    throw new Exception("Error al eliminar el alumno: " + ex.Message);
                }
                catch
                {
                    throw new Exception("Error inesperado");
                }
            }
        }

    }
}
